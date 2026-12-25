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
        renderFrame(i, totalFrames, timestampUs / 1000);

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
    encodeOfflineWebm,
  };
})(window);
