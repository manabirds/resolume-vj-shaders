/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh on pure black background",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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
  float midKick = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  mat2 rot45 = mat2(0.707106, -0.707106, 0.707106, 0.707106);
  vec2 p = rot45 * uv * uScale;
  float amp = uAmplitude * (1.0 + midKick * 1.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    float fi = float(i) - 6.0;
    float wave = sin(p.x * 0.8 + t + fi * 0.45) * amp;
    float lineD = abs(p.y - (fi * 0.8 + wave));
    float ribbon = 0.015 / (lineD + 0.012);
    vec3 c = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.95, 1.0), fract(fi * 0.25));
    col += c * ribbon * 0.35;
  }

  vec2 gridP = fract(p + 0.5) - 0.5;
  float crosshair = min(abs(gridP.x), abs(gridP.y));
  float crossMask = smoothstep(uNodeSize, 0.002, crosshair) * step(max(abs(gridP.x), abs(gridP.y)), uNodeSize * 2.5);
  col += vec3(0.8, 0.95, 1.0) * crossMask * (1.2 + midKick * 2.0);

  float vignette = smoothstep(1.3, 0.4, length(uv));
  col *= vignette;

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
