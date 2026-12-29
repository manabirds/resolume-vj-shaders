/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric DMX-style pixel-chased kinetic stage lighting bars with multi-layer core+halo bloom on pitch-black background",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;
const int MAX_BARS = 12;

vec2 barCapsuleDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.00001), 0.0, 1.0);
  return vec2(length(pa - ba * h), h);
}

float dmxHash(float idx, float cell) {
  return fract(sin(idx * 37.2 + cell * 19.7) * 43758.5453);
}

vec3 acesCurve(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);

  float highAudio = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);
  float loop8 = TIME * (TAU / 8.0);
  float phase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  vec3 col = vec3(0.0);

  for (int i = 0; i < MAX_BARS; i++) {
    if (float(i) < uBarCount) {
      float fi = float(i);
      float normIdx = fi / max(uBarCount - 1.0, 1.0);

      float xAnchor = mix(0.10, uSpread * 0.85, normIdx);
      float ySlide = 0.28 * sin(phase + fi * 0.65);
      float tilt = 0.38 * sin(phase * 0.5 + fi * 0.85);
      float halfLen = 0.16 + 0.06 * cos(fi * 1.4 - phase);

      vec2 dir = vec2(sin(tilt), cos(tilt)) * halfLen;
      vec2 center = vec2(xAnchor, ySlide);
      vec2 segRes = barCapsuleDist(p, center - dir, center + dir);

      float d = segRes.x;
      float tBar = segRes.y;

      float pixelCell = floor(tBar * 10.0);
      float cellRand = dmxHash(fi, pixelCell);
      float chaseWave = fract(tBar - phase / TAU * 2.0 + fi * 0.125);
      float dmxChase = smoothstep(0.35, 0.05, abs(chaseWave - 0.5)) * (0.45 + 0.55 * step(0.3, cellRand));

      float dutyCycle = sin(phase * 4.0 + fi * 1.3 + cellRand * 2.0) * 0.5 + 0.5;
      float strobeGate = mix(1.0, step(0.45, dutyCycle), uStrobe);

      float core = exp(-d * 145.0);
      float midGlow = exp(-d * 34.0);
      float halo = exp(-d * 11.0);

      vec3 outerHue = mix(vec3(0.08, 0.88, 1.0), vec3(1.0, 0.68, 0.18), mod(fi, 2.0) * 0.75 + dmxChase * 0.35);
      vec3 barCol = vec3(1.0, 0.98, 0.95) * core * 1.65;
      barCol += outerHue * (midGlow * 0.75 + halo * 0.32) * (0.55 + dmxChase * 0.85);
      barCol *= strobeGate * (0.7 + highAudio * 2.1);

      col += barCol;
    }
  }

  col = acesCurve(col);
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
