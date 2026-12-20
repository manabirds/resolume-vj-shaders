/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar rose-curve lotus mandala with glowing counter-rotating layers",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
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
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  float kPetals = floor(uPetals + 0.5);

  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) break;
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rot = theta + t * dir * (0.35 + fi * 0.12);
    float radius = (0.2 + fi * 0.12) * (1.0 + kick * 0.25);
    float rose = abs(cos(kPetals * rot));
    float d = abs(r - radius * rose);
    float glowAmount = uGlow / (d + 0.0035);
    vec3 layerCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + fi * 0.2 + t * 0.05));
    col += layerCol * glowAmount * (1.0 + kick * 0.8);
  }

  float centerGlow = (0.006 + kick * 0.01) / (r + 0.004);
  col += vec3(1.0, 0.9, 0.7) * centerGlow;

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
