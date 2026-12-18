/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Nebula Clouds and Ionized Gas Filaments",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float fbm(vec2 p, mat2 m) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 5; i++) {
    v += a * sin(p.x) * cos(p.y);
    p = m * p * 2.02;
    a *= 0.5;
  }
  return v;
}

vec3 cosinePal(float t) {
  return vec3(0.1, 0.05, 0.2) + vec3(0.5, 0.4, 0.6) * cos(6.28318 * (vec3(1.0, 0.8, 0.5) * t + vec3(0.65, 0.3, 0.15)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.4;
  
  mat2 m = rot(0.5);
  vec2 p = uv * uScale + tCirc;
  
  // Base gas clouds
  float n = fbm(p, m);
  float n2 = fbm(p + vec2(n, -n) * 0.7, m);
  
  // Ridged ionized gas filaments
  float filaments = pow(1.0 - abs(n2), 3.0) * uDensity;
  float boost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.8 + (audioBass * 0.5);
  
  vec3 col = cosinePal(n2 * 0.6 + length(uv) * 0.3);
  col += vec3(0.0, 0.8, 1.0) * filaments * (1.0 + boost);
  col += vec3(1.0, 0.6, 0.2) * pow(filaments, 2.5) * 1.5;
  
  // Stardust field
  vec2 starGrid = floor(uv * 80.0);
  float rnd = hash21(starGrid);
  float star = step(0.985, rnd) * pow(sin(rnd * 62.0 + t * 4.0) * 0.5 + 0.5, 8.0) * uStarfield;
  col += vec3(0.9, 0.95, 1.0) * star;
  
  gl_FragColor = vec4(col, 1.0);
}
