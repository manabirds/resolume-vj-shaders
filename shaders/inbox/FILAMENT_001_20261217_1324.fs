/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float snoise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1,0)), f.x), mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

float ridgedMF(vec2 p, vec2 rotC) {
  float v = 0.0, a = 0.6, f = 1.0;
  for(int i = 0; i < 4; i++) {
    float n = 1.0 - abs(snoise(p * f + rotC) * 2.0 - 1.0);
    v += a * n * n;
    f *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = max(1.0, floor(uSymmetry));
  a = abs(mod(a + 3.14159265 / sym, 6.2831853 / sym) - 3.14159265 / sym);
  uv = vec2(cos(a), sin(a)) * r;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 loopC = vec2(cos(t), sin(t)) * 1.2;
  
  float n = ridgedMF(uv * uScale, loopC);
  float energy = pow(n, uTightness * (1.0 + pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5)));
  
  vec3 coreCol = vec3(0.9, 0.95, 1.0);
  vec3 edgeCol = vec3(0.3, 0.1, 0.95);
  vec3 col = mix(edgeCol, coreCol, smoothstep(0.3, 0.9, energy)) * energy * 2.5;
  
  col = (1.0 - exp(-col * 1.3));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.01, 0.06, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.4, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
