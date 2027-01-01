/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Flowing silk and opal marble textures shift across the full frame with iridescent multi-layer reflections.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0},
    {"NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5},
    {"NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
float fbm(vec2 p) {
  float v = 0.0, a = 0.5;
  for (int i = 0; i < 3; i++) {
    v += a * noise(p);
    p = p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale;
  
  vec2 shift = vec2(cos(t), sin(t));
  vec2 q = vec2(fbm(p + shift), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2)), fbm(p + uWarpDepth * q + vec2(8.3, 2.8)));
  float f = fbm(p + r);
  
  vec3 col = vec3(0.1, 0.05, 0.2) + vec3(0.2, 0.5, 0.8) * q.x;
  col += vec3(0.8, 0.3, 0.6) * r.y;
  col += vec3(1.0, 0.9, 0.8) * f * uSheen;
  
  float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioLow;
  col *= (1.0 + audioBoost * 0.6);
  
  gl_FragColor = vec4(col, 1.0);
}
