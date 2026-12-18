/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Silk Opal Marble Visual Loop",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

float hash(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i = 0; i < 4; i++) {
    v += a * noise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float tProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  vec2 tVec = vec2(cos(tProgress * tau), sin(tProgress * tau));
  
  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tVec * 0.5), fbm(p + vec2(5.2, 1.3) - tVec * 0.3));
  vec2 r = vec2(fbm(p + uWarpDepth * q + tVec), fbm(p + uWarpDepth * q + vec2(8.3, 2.8) + tVec.yx));
  float f = fbm(p + r);
  
  vec3 colorA = vec3(0.05, 0.05, 0.2);
  vec3 colorB = vec3(0.4, 0.2, 0.5);
  vec3 colorC = vec3(1.0, 1.0, 1.0);
  vec3 colorD = vec3(0.0, 0.33, 0.67) + vec3(hueShift);
  
  vec3 col = palette(f + length(q) * 0.4 + length(r) * 0.2, colorA, colorB, colorC, colorD);
  
  vec2 eps = vec2(0.01, 0.0);
  float dfdx = fbm(p + eps.xy + r) - fbm(p - eps.xy + r);
  float dfdy = fbm(p + eps.yx + r) - fbm(p - eps.yx + r);
  vec3 n = normalize(vec3(-dfdx, -dfdy, 0.2));
  vec3 lDir = normalize(vec3(cos(tProgress * tau), sin(tProgress * tau), 0.8));
  float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  
  col += spec * uSheen * vec3(0.9, 0.8, 1.0);
  col *= 1.0 + pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.6;
  
  gl_FragColor = vec4(col, 1.0);
}
