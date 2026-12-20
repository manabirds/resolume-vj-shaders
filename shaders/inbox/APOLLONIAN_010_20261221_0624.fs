/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian gasket fractal with glowing tangent rings and pure black background",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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
  float audioKick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float s = 1.0;
  float fold = 0.5 + uFoldOffset + sin(t) * 0.05;
  float ringAccum = 0.0;

  for (int i = 0; i < 8; i++) {
    p = abs(p - fold) - fold;
    float d2 = max(dot(p, p), 0.0001);
    float k = (1.2 + audioKick * 0.3) / d2;
    p *= k;
    s *= k;
    ringAccum += exp(-abs(length(p) - 1.0) * 15.0) / float(i + 1);
  }

  float distField = (length(p) - 0.75) / s;
  float ringLine = uGlow / (abs(distField) + 0.0015);

  vec3 col = vec3(0.0, 0.9, 1.0) * ringLine;
  col += vec3(1.0, 0.7, 0.1) * ringAccum * 0.8;
  col += vec3(0.9, 0.95, 1.0) * (uGlow * 0.4 / (abs(length(uv) - 0.15) + 0.002));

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
