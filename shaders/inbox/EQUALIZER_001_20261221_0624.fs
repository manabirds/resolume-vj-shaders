/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer with peak-hold on pure black background",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  float aLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float aMid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  float aHigh = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  vec2 p = vec2(abs(uv.x), uv.y + 0.35);
  float totalBars = clamp(floor(uBarCount), 8.0, 32.0);
  float barW = 0.95 / totalBars;
  float colIndex = floor(p.x / barW);
  float barNorm = colIndex / totalBars;

  vec3 col = vec3(0.0);
  if (colIndex < totalBars && p.y >= 0.0 && p.y <= 0.8) {
    float synthH = 0.25 + 0.2 * sin(barNorm * 12.0 - t * 2.0) + 0.15 * cos(barNorm * 24.0 + t);
    float audEnv = mix(aLow, aMid, smoothstep(0.0, 0.5, barNorm));
    audEnv = mix(audEnv, aHigh, smoothstep(0.5, 1.0, barNorm));
    float h = clamp(synthH + audEnv * 0.5, 0.05, 0.78);

    float segs = clamp(floor(uSegments), 8.0, 40.0);
    float segH = 0.8 / segs;
    float segIndex = floor(p.y / segH);
    float segNorm = segIndex / segs;

    float cellX = fract(p.x / barW);
    float cellY = fract(p.y / segH);
    float padX = smoothstep(0.12, 0.18, cellX) * (1.0 - smoothstep(0.82, 0.88, cellX));
    float padY = smoothstep(0.15, 0.22, cellY) * (1.0 - smoothstep(0.78, 0.85, cellY));
    float cellMask = padX * padY;

    if (p.y <= h) {
      vec3 base = mix(vec3(0.0, 0.7, 1.0), vec3(0.2, 0.95, 0.9), segNorm);
      col = (base + vec3(0.3) * segNorm) * cellMask * 1.5;
    }

    float peakH = h + segH * 0.8;
    if (abs(p.y - peakH) < segH * 0.5) {
      col += vec3(1.0, 0.15, 0.7) * cellMask * 2.2;
    }
  }

  col *= smoothstep(1.15, 0.75, abs(uv.x));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
