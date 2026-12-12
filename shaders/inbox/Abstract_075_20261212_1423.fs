/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [0.05, 0.9, 1.0, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.5, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + 1e-10)), d / (q.x + 1e-10), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.5;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + r * swirlTwist - t;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Multi-octave domain warping (closed circular motion)
  vec2 cLoop = vec2(cos(t), sin(t)) * 0.45;
  vec2 w1 = vec2(sin(p.y * 3.0 + cLoop.x), cos(p.x * 3.0 + cLoop.y));
  vec2 w2 = vec2(cos(w1.y * 4.0 - cLoop.y), sin(w1.x * 4.0 + cLoop.x));
  
  float plasma = sin(w2.x * 3.5 + w2.y * 3.5 + r * 5.0 - beat * 2.0);
  plasma = plasma * 0.5 + 0.5;
  
  vec3 col = mix(colorA.rgb, colorB.rgb, plasma);
  col += vec3(0.9, 0.8, 0.2) * pow(plasma, 4.0) * (1.0 + beat);
  col *= (1.1 - r * 0.45) * contrastBoost;
  
  vec3 hsv = rgb2hsv(col);
  hsv.y *= saturation;
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col / (1.0 + col * 0.25), 1.0);
}
