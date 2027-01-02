/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "GLITCHCORE_003: Corrupted Hex Overload with shattered hexagonal wireframe lattice tearing diagonally, warning crimson error bars, white strobe bursts, inverted glitch patches, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GLITCHCORE", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Crash Speed", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uFaultAmt", "LABEL": "Error Chaos", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Error Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float hexLine(vec2 p, float scale) {
  p *= scale;
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  vec2 gv = dot(h.xy, h.xy) < dot(h.zw, h.zw) ? h.xy : h.zw;
  vec2 q = abs(gv);
  return abs(0.5 - max(dot(q, normalize(s)), q.x)) / scale;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float qt = floor(t * 10.0);

  // Diagonal fault tear displacement
  float diagId = floor((uv.x * 0.7 - uv.y) * 9.0 + qt * 0.4);
  float drnd = hash21(vec2(diagId, qt));
  float shift = step(0.68 - uAudioHigh * 0.22, drnd) * (drnd - 0.5) * 0.34 * uFaultAmt;
  vec2 p = uv * (1.0 - uAudioBass * 0.16) + vec2(shift, -shift * 0.45);

  float dHex = hexLine(p + vec2(t * 0.08, 0.0), 7.5) - 0.004;
  float dHexR = hexLine(p + vec2(t * 0.08 + 0.012 * (1.0 + uAudioHigh), 0.0), 7.5) - 0.004;
  float dHexB = hexLine(p + vec2(t * 0.08 - 0.012 * (1.0 + uAudioHigh), 0.0), 7.5) - 0.004;

  float hR = 1.0 - smoothstep(0.0, px * 1.8, dHexR);
  float hG = 1.0 - smoothstep(0.0, px * 1.8, dHex);
  float hB = 1.0 - smoothstep(0.0, px * 1.8, dHexB);

  vec3 col = vec3(0.016, 0.004, 0.008);
  vec3 errRed = vec3(1.62, 0.10, 0.16);
  vec3 white = vec3(1.56, 1.56, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  col += (vec3(hR * 1.5, hG * 0.45, hB * 1.35) + errRed * exp(-max(dHex, 0.0) * 32.0) * 0.38) * hiBoost;

  // Flashing horizontal crimson warning error bars
  float rowId = floor(uv.y * 14.0);
  float rowRnd = hash21(vec2(rowId, qt * 2.3));
  float errBar = step(0.84 - uAudioBass * 0.10, rowRnd) * step(abs(fract(uv.x * 4.0 + rowRnd) - 0.5), 0.38);
  col += mix(errRed, white, step(0.92, rowRnd)) * errBar * 0.85;

  // Brief inverted patch on high-energy hits
  float inv = step(0.88, drnd) * uFaultAmt;
  col = mix(col, vec3(1.1) - col * 0.85, inv * 0.72);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
