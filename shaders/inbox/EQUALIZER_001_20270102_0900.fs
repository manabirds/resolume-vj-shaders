/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp segmented LED spectrum columns mirror vertically from a glowing central horizon against pure black, leaving crisp ballistic peak-hold caps hovering in the void.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);

  float aLow = shapeAudio(uAudioLow);
  float aMid = shapeAudio(uAudioMid);
  float aHigh = shapeAudio(uAudioHigh);

  vec2 p = vec2(abs(uv.x), abs(uv.y));
  float maxW = 0.95;
  if (p.x > maxW) { gl_FragColor = vec4(0.0); return; }

  float barWidth = maxW / uBarCount;
  float barIdx = floor(p.x / barWidth);
  float barFractX = (fract(p.x / barWidth) - 0.5) * barWidth;

  float normIdx = barIdx / uBarCount;
  float audioWeight = mix(aLow, mix(aMid, aHigh, smoothstep(0.3, 0.8, normIdx)), smoothstep(0.0, 0.35, normIdx));

  float wave = 0.25 + 0.2 * sin(t * 3.0 + normIdx * PI * 2.0) + 0.15 * cos(t * 1.5 - normIdx * 4.0);
  float targetH = clamp(wave * 0.5 + audioWeight * 0.65, 0.05, 0.48);
  float peakH = clamp(targetH + 0.04 + 0.02 * sin(t * 5.0 + normIdx * 12.0), 0.06, 0.5);

  float segH = 0.5 / uSegments;
  float segGap = segH * 0.22;
  float segY = floor(p.y / segH) * segH;
  float inSegY = fract(p.y / segH) * segH;

  vec3 col = vec3(0.0);
  bool insideBarX = abs(barFractX) < (barWidth * 0.38);

  if (insideBarX && inSegY > segGap && segY < targetH) {
    float segNorm = segY / 0.5;
    float hue = fract(0.55 - segNorm * 0.3 + hueShift);
    vec3 segCol = 0.5 + 0.5 * cos(6.28318 * (hue + vec3(0.0, 0.33, 0.67)));
    col = segCol * (1.2 + audioWeight * 0.8);
  }

  if (insideBarX && abs(p.y - peakH) < (segH * 0.3)) {
    col = vec3(1.0, 0.1, 0.6) * 1.8;
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(1.15, 0.75, abs(uv.x));

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
