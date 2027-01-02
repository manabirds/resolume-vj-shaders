// Copyright (c) DJ/VJ Manabirds. All rights reserved.
// No AI training or unauthorized scraping.
// Offline WebCodecs VideoEncoder + lightweight WebM (VP9/VP8) muxer.
(function (global) {
  'use strict';

  const TIMECODE_SCALE_NS = 100000; // 0.1ms per tick (accurate for 30/60/120fps)
  const TICKS_PER_SEC = 10000;

  function vintBytes(val) {
    if (val < 0x7f) return [0x80 | val];
    if (val < 0x3fff) return [0x40 | (val >> 8), val & 0xff];
    if (val < 0x1fffff) return [0x20 | (val >> 16), (val >> 8) & 0xff, val & 0xff];
    if (val < 0x0fffffff) return [0x10 | (val >> 24), (val >> 16) & 0xff, (val >> 8) & 0xff, val & 0xff];
    throw new Error('VINT value too large: ' + val);
  }

  function uintBytes(val) {
    if (val === 0) return [0];
    const out = [];
    let v = Math.floor(val);
    while (v > 0) {
      out.unshift(v & 0xff);
      v = Math.floor(v / 256);
    }
    return out;
  }

  function float64Bytes(val) {
    const buf = new ArrayBuffer(8);
    new DataView(buf).setFloat64(0, val, false);
    return Array.from(new Uint8Array(buf));
  }

  function strBytes(str) {
    const out = [];
    for (let i = 0; i < str.length; i++) out.push(str.charCodeAt(i) & 0xff);
    return out;
  }

  function ebmlEl(idBytes, payloadBytes) {
    const size = vintBytes(payloadBytes.length);
    const out = new Uint8Array(idBytes.length + size.length + payloadBytes.length);
    out.set(idBytes, 0);
    out.set(size, idBytes.length);
    out.set(payloadBytes, idBytes.length + size.length);
    return out;
  }

  function concatU8(chunks) {
    let total = 0;
    for (let i = 0; i < chunks.length; i++) total += chunks[i].length;
    const out = new Uint8Array(total);
    let off = 0;
    for (let i = 0; i < chunks.length; i++) {
      out.set(chunks[i], off);
      off += chunks[i].length;
    }
    return out;
  }

  class WebmMuxer {
    constructor({ width, height, codecId = 'V_VP9', durationTicks = 0 }) {
      this.width = width;
      this.height = height;
      this.codecId = codecId;
      this.durationTicks = durationTicks;
      this.chunks = [];
      this.clusterFrames = [];
      this.clusterStartTick = 0;
      this._writeHeader();
    }

    _writeHeader() {
      const ebmlHeader = ebmlEl([0x1a, 0x45, 0xdf, 0xa3], concatU8([
        ebmlEl([0x42, 0x86], [1]), // EBMLVersion
        ebmlEl([0x42, 0xf7], [1]), // EBMLReadVersion
        ebmlEl([0x42, 0xf2], [4]), // EBMLMaxIDLength
        ebmlEl([0x42, 0xf3], [8]), // EBMLMaxSizeLength
        ebmlEl([0x42, 0x82], strBytes('webm')), // DocType
        ebmlEl([0x42, 0x87], [2]), // DocTypeVersion
        ebmlEl([0x42, 0x85], [2]), // DocTypeReadVersion
      ]));

      // Segment with unknown size (0x01ffffffffffffff)
      const segHeader = new Uint8Array([0x18, 0x53, 0x80, 0x67, 0x01, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff, 0xff]);

      const infoChildren = [
        ebmlEl([0x2a, 0xd7, 0xb1], uintBytes(TIMECODE_SCALE_NS)),
        ebmlEl([0x4d, 0x80], strBytes('KiwamiVJ')),
        ebmlEl([0x57, 0x41], strBytes('KiwamiVJ')),
      ];
      if (this.durationTicks > 0) {
        infoChildren.push(ebmlEl([0x44, 0x89], float64Bytes(this.durationTicks)));
      }
      const infoEl = ebmlEl([0x15, 0x49, 0xa9, 0x66], concatU8(infoChildren));

      const videoEl = ebmlEl([0xe0], concatU8([
        ebmlEl([0xb0], uintBytes(this.width)),
        ebmlEl([0xba], uintBytes(this.height)),
      ]));

      const trackEntry = ebmlEl([0xae], concatU8([
        ebmlEl([0xd7], [1]), // TrackNumber
        ebmlEl([0x73, 0xc5], [1]), // TrackUID
        ebmlEl([0x83], [1]), // TrackType: video
        ebmlEl([0x86], strBytes(this.codecId)), // CodecID
        videoEl,
      ]));

      const tracksEl = ebmlEl([0x16, 0x54, 0xae, 0x6b], trackEntry);
      this.chunks.push(ebmlHeader, segHeader, infoEl, tracksEl);
    }

    _flushCluster() {
      if (!this.clusterFrames.length) return;
      const tcEl = ebmlEl([0xe7], uintBytes(this.clusterStartTick));
      const payload = concatU8([tcEl, ...this.clusterFrames]);
      this.chunks.push(ebmlEl([0x1f, 0x43, 0xb6, 0x75], payload));
      this.clusterFrames = [];
    }

    addVideoChunk(chunk) {
      const tick = Math.max(0, Math.round((chunk.timestamp / 1e6) * TICKS_PER_SEC));
      const rel = tick - this.clusterStartTick;
      const isKey = chunk.type === 'key';

      if (this.clusterFrames.length === 0) {
        this.clusterStartTick = tick;
      } else if (rel > 10000 || (isKey && rel > 2500)) {
        this._flushCluster();
        this.clusterStartTick = tick;
      }

      const relTick = Math.max(-32768, Math.min(32767, tick - this.clusterStartTick));
      const data = new Uint8Array(chunk.byteLength);
      chunk.copyTo(data);

      const block = new Uint8Array(4 + data.length);
      block[0] = 0x81; // Track 1 VINT
      block[1] = (relTick >> 8) & 0xff;
      block[2] = relTick & 0xff;
      block[3] = isKey ? 0x80 : 0x00;
      block.set(data, 4);

      this.clusterFrames.push(ebmlEl([0xa3], block));
    }

    finalize() {
      this._flushCluster();
      return new Blob(this.chunks, { type: 'video/webm' });
    }
  }

  function isWebCodecsSupported() {
    return typeof global.VideoEncoder === 'function' && typeof global.VideoFrame === 'function';
  }

  function u32be(v) {
    return [(v >>> 24) & 0xff, (v >>> 16) & 0xff, (v >>> 8) & 0xff, v & 0xff];
  }

  function u16be(v) {
    return [(v >>> 8) & 0xff, v & 0xff];
  }

  function mp4Box(type, ...parts) {
    let total = 8;
    for (const p of parts) total += p.length;
    const out = new Uint8Array(total);
    out.set(u32be(total), 0);
    for (let i = 0; i < 4; i++) out[4 + i] = type.charCodeAt(i) & 0xff;
    let off = 8;
    for (const p of parts) {
      out.set(p, off);
      off += p.length;
    }
    return out;
  }

  function mp4FullBox(type, version, flags, ...parts) {
    const hdr = new Uint8Array([version & 0xff, (flags >> 16) & 0xff, (flags >> 8) & 0xff, flags & 0xff]);
    return mp4Box(type, hdr, ...parts);
  }

  function extractAvcCFromAnnexB(buf) {
    const u8 = buf instanceof Uint8Array ? buf : new Uint8Array(buf);
    if (u8.length >= 7 && u8[0] === 1) return u8;
    const nalus = [];
    let i = 0;
    while (i < u8.length) {
      let sc = 0;
      if (i + 3 < u8.length && u8[i] === 0 && u8[i + 1] === 0 && u8[i + 2] === 1) sc = 3;
      else if (i + 4 < u8.length && u8[i] === 0 && u8[i + 1] === 0 && u8[i + 2] === 0 && u8[i + 3] === 1) sc = 4;
      if (sc === 0) { i++; continue; }
      const start = i + sc;
      let end = u8.length;
      for (let j = start; j + 2 < u8.length; j++) {
        if (u8[j] === 0 && u8[j + 1] === 0 && (u8[j + 2] === 1 || (j + 3 < u8.length && u8[j + 2] === 0 && u8[j + 3] === 1))) {
          end = j;
          break;
        }
      }
      if (end > start) nalus.push(u8.subarray(start, end));
      i = end;
    }
    let sps = null;
    let pps = null;
    for (const n of nalus) {
      const ntype = n[0] & 0x1f;
      if (ntype === 7 && !sps) sps = n;
      else if (ntype === 8 && !pps) pps = n;
    }
    if (!sps || !pps) return null;
    const out = new Uint8Array(11 + sps.length + pps.length);
    out[0] = 1;
    out[1] = sps[1] || 0x42;
    out[2] = sps[2] || 0xe0;
    out[3] = sps[3] || 0x1e;
    out[4] = 0xff;
    out[5] = 0xe1;
    out[6] = (sps.length >> 8) & 0xff;
    out[7] = sps.length & 0xff;
    out.set(sps, 8);
    const pOff = 8 + sps.length;
    out[pOff] = 1;
    out[pOff + 1] = (pps.length >> 8) & 0xff;
    out[pOff + 2] = pps.length & 0xff;
    out.set(pps, pOff + 3);
    return out;
  }

  class Mp4Muxer {
    constructor({ width, height, fps }) {
      this.width = width;
      this.height = height;
      this.timescale = 90000;
      this.sampleDelta = Math.max(1, Math.round(this.timescale / Math.max(1, fps)));
      this.samples = [];
      this.syncIndices = [];
      this.avcC = null;
      this.totalBytes = 0;
    }

    addVideoChunk(chunk, meta) {
      if (!this.avcC && meta && meta.decoderConfig && meta.decoderConfig.description) {
        this.avcC = extractAvcCFromAnnexB(meta.decoderConfig.description) || new Uint8Array(meta.decoderConfig.description);
      }
      const data = new Uint8Array(chunk.byteLength);
      chunk.copyTo(data);
      if (!this.avcC) {
        const maybe = extractAvcCFromAnnexB(data);
        if (maybe) this.avcC = maybe;
      }
      const idx = this.samples.length + 1;
      if (chunk.type === 'key') this.syncIndices.push(idx);
      this.samples.push(data);
      this.totalBytes += data.length;
    }

    finalize() {
      const ftyp = mp4Box(
        'ftyp',
        new Uint8Array(strBytes('isom')),
        new Uint8Array(u32be(0x200)),
        new Uint8Array(strBytes('isomiso2avc1mp41'))
      );

      const mdatDataOffset = ftyp.length + 8;
      const mdatHdr = new Uint8Array(8);
      mdatHdr.set(u32be(8 + this.totalBytes), 0);
      mdatHdr.set(strBytes('mdat'), 4);

      const sampleCount = this.samples.length;
      const duration = Math.max(this.sampleDelta, sampleCount * this.sampleDelta);
      const matrix = new Uint8Array([
        0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0,
        0, 0, 0, 0, 0, 0, 0, 0, 0x40, 0, 0, 0,
      ]);

      const mvhd = mp4FullBox('mvhd', 0, 0, new Uint8Array([
        ...u32be(0), ...u32be(0),
        ...u32be(this.timescale),
        ...u32be(duration),
        ...u32be(0x00010000),
        ...u16be(0x0100),
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        ...matrix,
        ...new Array(24).fill(0),
        ...u32be(2),
      ]));

      const tkhd = mp4FullBox('tkhd', 0, 3, new Uint8Array([
        ...u32be(0), ...u32be(0),
        ...u32be(1),
        ...u32be(0),
        ...u32be(duration),
        0, 0, 0, 0, 0, 0, 0, 0,
        ...u16be(0), ...u16be(0), ...u16be(0), ...u16be(0),
        ...matrix,
        ...u32be(this.width << 16),
        ...u32be(this.height << 16),
      ]));

      const mdhd = mp4FullBox('mdhd', 0, 0, new Uint8Array([
        ...u32be(0), ...u32be(0),
        ...u32be(this.timescale),
        ...u32be(duration),
        ...u16be(0x55c4),
        ...u16be(0),
      ]));

      const hdlr = mp4FullBox('hdlr', 0, 0, new Uint8Array([
        ...u32be(0),
        ...strBytes('vide'),
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        ...strBytes('VideoHandler'), 0,
      ]));

      const vmhd = mp4FullBox('vmhd', 0, 1, new Uint8Array(8));
      const urlBox = mp4FullBox('url ', 0, 1);
      const dref = mp4FullBox('dref', 0, 0, new Uint8Array(u32be(1)), urlBox);
      const dinf = mp4Box('dinf', dref);

      const avcCData = this.avcC || new Uint8Array([1, 0x42, 0xe0, 0x1e, 0xff, 0xe0, 0]);
      const avcCBox = mp4Box('avcC', avcCData);
      const avc1Header = new Uint8Array([
        0, 0, 0, 0, 0, 0,
        ...u16be(1),
        ...u16be(0), ...u16be(0),
        0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
        ...u16be(this.width),
        ...u16be(this.height),
        ...u32be(0x00480000),
        ...u32be(0x00480000),
        ...u32be(0),
        ...u16be(1),
        ...new Array(32).fill(0),
        ...u16be(0x0018),
        ...u16be(0xffff),
      ]);
      const avc1 = mp4Box('avc1', avc1Header, avcCBox);
      const stsd = mp4FullBox('stsd', 0, 0, new Uint8Array(u32be(1)), avc1);

      const stts = mp4FullBox('stts', 0, 0, new Uint8Array([
        ...u32be(sampleCount > 0 ? 1 : 0),
        ...(sampleCount > 0 ? [...u32be(sampleCount), ...u32be(this.sampleDelta)] : []),
      ]));

      const syncArr = this.syncIndices.length ? this.syncIndices : (sampleCount > 0 ? [1] : []);
      const stssBytes = new Uint8Array(4 + syncArr.length * 4);
      stssBytes.set(u32be(syncArr.length), 0);
      syncArr.forEach((sIdx, i) => stssBytes.set(u32be(sIdx), 4 + i * 4));
      const stss = mp4FullBox('stss', 0, 0, stssBytes);

      const stsc = mp4FullBox('stsc', 0, 0, new Uint8Array([
        ...u32be(sampleCount > 0 ? 1 : 0),
        ...(sampleCount > 0 ? [...u32be(1), ...u32be(sampleCount), ...u32be(1)] : []),
      ]));

      const stszBytes = new Uint8Array(8 + sampleCount * 4);
      stszBytes.set(u32be(0), 0);
      stszBytes.set(u32be(sampleCount), 4);
      for (let i = 0; i < sampleCount; i++) {
        stszBytes.set(u32be(this.samples[i].length), 8 + i * 4);
      }
      const stsz = mp4FullBox('stsz', 0, 0, stszBytes);

      const stco = mp4FullBox('stco', 0, 0, new Uint8Array([
        ...u32be(sampleCount > 0 ? 1 : 0),
        ...(sampleCount > 0 ? u32be(mdatDataOffset) : []),
      ]));

      const stbl = mp4Box('stbl', stsd, stts, stss, stsc, stsz, stco);
      const minf = mp4Box('minf', vmhd, dinf, stbl);
      const mdia = mp4Box('mdia', mdhd, hdlr, minf);
      const trak = mp4Box('trak', tkhd, mdia);
      const moov = mp4Box('moov', mvhd, trak);

      return new Blob([ftyp, mdatHdr, ...this.samples, moov], { type: 'video/mp4' });
    }
  }

  async function pickWebCodecsMp4Config({ width, height, fps, bitrate }) {
    if (!isWebCodecsSupported()) return null;
    const evenW = Math.max(2, width & ~1);
    const evenH = Math.max(2, height & ~1);
    const codecs = ['avc1.42E01E', 'avc1.4D401F', 'avc1.640028', 'avc1.42001E'];
    for (const codec of codecs) {
      try {
        const cfg = {
          codec,
          width: evenW,
          height: evenH,
          bitrate,
          framerate: fps,
          avc: { format: 'avc' },
        };
        const res = await global.VideoEncoder.isConfigSupported(cfg);
        if (res && res.supported) {
          return {
            codec,
            label: 'MP4 (H.264 WebCodecs)',
            config: res.config || cfg,
          };
        }
      } catch (_) {}
    }
    return null;
  }

  async function encodeOfflineMp4({
    canvas,
    width,
    height,
    fps,
    bitrate,
    durationSec,
    renderFrame,
    onProgress,
    shouldAbort,
    yieldInterval = 4,
  }) {
    const picked = await pickWebCodecsMp4Config({ width, height, fps, bitrate });
    if (!picked) {
      throw new Error('このブラウザは WebCodecs (H.264) MP4 オフラインエンコードに非対応です');
    }
    const encW = picked.config.width || Math.max(2, width & ~1);
    const encH = picked.config.height || Math.max(2, height & ~1);
    const totalFrames = Math.max(1, Math.round(durationSec * fps));
    const frameDurUs = Math.round(1e6 / fps);
    const muxer = new Mp4Muxer({ width: encW, height: encH, fps });

    let encoderError = null;
    const encoder = new global.VideoEncoder({
      output: (chunk, meta) => muxer.addVideoChunk(chunk, meta),
      error: (err) => {
        encoderError = err instanceof Error ? err : new Error(String(err));
      },
    });
    encoder.configure(picked.config);

    try {
      const keyInterval = Math.max(1, Math.round(fps * 2));
      for (let i = 0; i < totalFrames; i++) {
        if (encoderError) throw encoderError;
        if (shouldAbort && shouldAbort()) {
          return { aborted: true, blob: null, ext: 'mp4', label: picked.label };
        }
        const timestampUs = i * frameDurUs;
        await renderFrame(i, totalFrames, timestampUs / 1000);

        const frame = new global.VideoFrame(canvas, {
          timestamp: timestampUs,
          duration: frameDurUs,
        });
        try {
          encoder.encode(frame, { keyFrame: i % keyInterval === 0 });
        } finally {
          frame.close();
        }
        if (onProgress) onProgress(i + 1, totalFrames);

        while (encoder.encodeQueueSize > 8) {
          if (encoderError) throw encoderError;
          if (shouldAbort && shouldAbort()) {
            return { aborted: true, blob: null, ext: 'mp4', label: picked.label };
          }
          await new Promise((r) => setTimeout(r, 0));
        }
        if ((i + 1) % yieldInterval === 0 || i + 1 === totalFrames) {
          await new Promise((r) => setTimeout(r, 0));
        }
      }

      if (encoderError) throw encoderError;
      if (shouldAbort && shouldAbort()) {
        return { aborted: true, blob: null, ext: 'mp4', label: picked.label };
      }
      await encoder.flush();
      if (encoderError) throw encoderError;

      const blob = muxer.finalize();
      return { aborted: false, blob, ext: 'mp4', label: picked.label };
    } finally {
      try {
        if (encoder.state !== 'closed') encoder.close();
      } catch (_) {}
    }
  }

  async function pickWebCodecsConfig({ width, height, fps, bitrate }) {
    if (!isWebCodecsSupported()) return null;
    const candidates = [
      { codec: 'vp09.00.10.08', codecId: 'V_VP9', label: 'WebM (VP9 WebCodecs)' },
      { codec: 'vp8', codecId: 'V_VP8', label: 'WebM (VP8 WebCodecs)' },
    ];
    for (const c of candidates) {
      try {
        const res = await global.VideoEncoder.isConfigSupported({
          codec: c.codec,
          width,
          height,
          bitrate,
          framerate: fps,
        });
        if (res && res.supported) {
          return {
            ...c,
            config: res.config || {
              codec: c.codec,
              width,
              height,
              bitrate,
              framerate: fps,
            },
          };
        }
      } catch (_) {}
    }
    return null;
  }

  async function encodeOfflineWebm({
    canvas,
    width,
    height,
    fps,
    bitrate,
    durationSec,
    renderFrame,
    onProgress,
    shouldAbort,
    yieldInterval = 4,
  }) {
    const picked = await pickWebCodecsConfig({ width, height, fps, bitrate });
    if (!picked) {
      throw new Error('このブラウザは WebCodecs (VP9/VP8) オフラインエンコードに非対応です');
    }

    const totalFrames = Math.max(1, Math.round(durationSec * fps));
    const frameDurUs = Math.round(1e6 / fps);
    const totalTicks = Math.round(durationSec * TICKS_PER_SEC);
    const muxer = new WebmMuxer({
      width,
      height,
      codecId: picked.codecId,
      durationTicks: totalTicks,
    });

    let encoderError = null;
    const encoder = new global.VideoEncoder({
      output: (chunk) => muxer.addVideoChunk(chunk),
      error: (err) => {
        encoderError = err instanceof Error ? err : new Error(String(err));
      },
    });
    encoder.configure(picked.config);

    try {
      const keyInterval = Math.max(1, Math.round(fps * 2));
      for (let i = 0; i < totalFrames; i++) {
        if (encoderError) throw encoderError;
        if (shouldAbort && shouldAbort()) {
          return { aborted: true, blob: null, ext: 'webm', label: picked.label };
        }

        const timestampUs = i * frameDurUs;
        await renderFrame(i, totalFrames, timestampUs / 1000);

        const frame = new global.VideoFrame(canvas, {
          timestamp: timestampUs,
          duration: frameDurUs,
        });
        try {
          encoder.encode(frame, { keyFrame: i % keyInterval === 0 });
        } finally {
          frame.close();
        }

        if (onProgress) onProgress(i + 1, totalFrames);

        while (encoder.encodeQueueSize > 8) {
          if (encoderError) throw encoderError;
          if (shouldAbort && shouldAbort()) {
            return { aborted: true, blob: null, ext: 'webm', label: picked.label };
          }
          await new Promise((r) => setTimeout(r, 0));
        }

        if ((i + 1) % yieldInterval === 0 || i + 1 === totalFrames) {
          await new Promise((r) => setTimeout(r, 0));
        }
      }

      if (encoderError) throw encoderError;
      if (shouldAbort && shouldAbort()) {
        return { aborted: true, blob: null, ext: 'webm', label: picked.label };
      }
      await encoder.flush();
      if (encoderError) throw encoderError;

      const blob = muxer.finalize();
      return { aborted: false, blob, ext: 'webm', label: picked.label };
    } finally {
      try {
        if (encoder.state !== 'closed') encoder.close();
      } catch (_) {}
    }
  }

  global.VJVideoExporter = {
    isWebCodecsSupported,
    pickWebCodecsConfig,
    pickWebCodecsMp4Config,
    encodeOfflineWebm,
    encodeOfflineMp4,
  };
})(window);
