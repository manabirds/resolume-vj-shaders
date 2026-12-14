/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Neon Plasma Aurora Fluid Texture",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "swirl", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.05, 0.4, 0.95, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [0.85, 0.1, 0.8, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 tCircle = vec2(cos(loopRad), sin(loopRad));
  vec2 p = uv * scale;

  // Multi-frequency plasma warp
  float v1 = sin(p.x * 2.0 + tCircle.x * 1.5);
  float v2 = sin(p.y * 2.0 + tCircle.y * 1.5);
  float v3 = sin(p.x * swirl + p.y * swirl + loopRad);
  float r = length(uv);
  float v4 = sin(r * 4.0 - loopRad * 2.0);

  float plasma = (v1 + v2 + v3 + v4) * 0.25;
  vec3 col = mix(colorA.rgb, colorB.rgb, plasma * 0.5 + 0.5);
  col += vec3(0.1, 0.9, 0.6) * sin(plasma * 3.14159 + loopRad) * 0.3;

  // Soft vignette to keep center clean for foreground logos
  col *= 0.65 + 0.35 * smoothstep(0.1, 0.8, r) + beatPulse * 0.2;

  vec3 hsv = rgb2hsv(col);
  hsv.y = clamp(hsv.y * saturation, 0.0, 1.0);
  col = hsv2rgb(hsv);

  col = applyHue(col, hueShift);
  gl_FragColor = vec4(col, 1.0);
}
