/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Silky opal marble domain warping visual",
  "CREDIT": "Resolume Expert",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0; float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 5; i++) { v += a * noise(p); p = rot * p * 2.02; a *= 0.5; }
  return v;
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.30, 0.55, 0.85);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tCircle * 0.4), fbm(p + vec2(4.2, 1.7) - tCircle * 0.3));
  vec2 r = vec2(fbm(p + uWarpDepth * q + tCircle + vec2(1.7, 9.2)), fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tCircle));
  float f = fbm(p + r);

  vec3 col = palette(f + length(q) * 0.4 - length(r) * 0.3);
  vec2 grad = vec2(dFdx(f), dFdy(f));
  float sheen = pow(max(1.0 - length(grad) * 12.0, 0.0), 4.0) * uSheen;
  col += vec3(0.9, 0.85, 1.0) * sheen;
  col += kick * 0.3 * vec3(0.3, 0.6, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
