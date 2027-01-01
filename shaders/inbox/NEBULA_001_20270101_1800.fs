/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep-space nebula clouds, ionized gas filaments, and glittering stardust drift across the full immersive frame.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0},
    {"NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5},
    {"NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5},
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
  mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale + vec2(cos(t * 0.2), sin(t * 0.2)) * 0.2;
  
  float n = fbm(p);
  float ridged = pow(1.0 - abs(noise(p * 1.5 + t * 0.1)), 3.0);
  float cloud = fbm(p + vec2(n)) * uDensity;
  
  vec3 col = vec3(0.05, 0.02, 0.15);
  col += vec3(0.1, 0.4, 0.8) * cloud;
  col += vec3(0.8, 0.2, 0.6) * ridged * 1.2;
  
  // Stardust
  float stars = pow(hash(uv * 400.0), 20.0) * uStarfield;
  col += vec3(1.0, 0.9, 0.8) * stars;
  
  float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioLow;
  col *= (1.0 + audioBoost * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}
