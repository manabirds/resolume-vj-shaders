/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Dynamic Vibrant Aurora Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "swirl", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryTone", "TYPE": "color", "DEFAULT": [0.0, 0.9, 0.8, 1.0] },
    { "NAME": "secondaryTone", "TYPE": "color", "DEFAULT": [0.8, 0.1, 0.9, 1.0] }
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
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Vortex domain warping
  float angle = a + r * swirl + tCirc.x * 0.5;
  vec2 p = vec2(cos(angle), sin(angle)) * r * 2.5;
  
  float w1 = sin(p.x * 2.0 + tCirc.x * 1.5 + sin(p.y * 2.5 + tCirc.y));
  float w2 = cos(p.y * 2.2 - tCirc.y * 1.5 + cos(p.x * 2.8 - tCirc.x));
  float wave = sin(w1 * 2.5 + w2 * 2.5 + tCirc.x);
  
  vec3 aurora1 = primaryTone.rgb * (0.5 + 0.5 * sin(wave * 3.14159265 + colorFlow * 1.0));
  vec3 aurora2 = secondaryTone.rgb * (0.5 + 0.5 * cos(wave * 3.14159265 - colorFlow * 2.0));
  vec3 col = mix(aurora1, aurora2, smoothstep(-0.8, 0.8, w1));
  
  // Center softening for logo clarity in Layer 2
  col *= 0.4 + 0.6 * smoothstep(0.0, 0.8, r);
  
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * audioBass * 0.25;
  col += vec3(pulse);
  
  vec3 hsv = rgb2hsv(col);
  hsv.y = clamp(hsv.y * saturation, 0.0, 1.0);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  gl_FragColor = vec4(col, 1.0);
}
