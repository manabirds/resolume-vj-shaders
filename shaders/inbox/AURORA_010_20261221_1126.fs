/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Undulating anisotropic aurora curtains",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = p * 2.02 + vec2(1.2, 3.4);
    a *= 0.5;
  }
  return v;
}

vec3 auroraPalette(float t) {
  vec3 a = vec3(0.1, 0.5, 0.4);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float shimmer = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.01, 0.02, 0.04);
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float phase = fi * 1.57;
    vec2 p = vec2(uv.x * uScale + fi * 1.2, uv.y * 0.25);
    float wave = sin(uv.x * 3.0 + t + phase) * 0.12;
    float n = fbm(vec2(p.x + t * 0.3, p.y * 4.0));
    
    float baseEdge = -0.25 + fi * 0.12 + wave + (n - 0.5) * uHeight;
    float hDist = uv.y - baseEdge;
    
    if (hDist > 0.0) {
      float lum = exp(-hDist * 5.0) * smoothstep(0.0, 0.05, hDist);
      lum *= (0.6 + 0.4 * n) * uIntensity;
      vec3 pal = auroraPalette(fi * 0.25 + uv.x * 0.2 + lum * 0.5);
      col += pal * lum * (1.0 + shimmer * 1.5);
    }
  }
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
