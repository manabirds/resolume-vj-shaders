/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0,0.0)), hash(i + vec2(1.0,0.0)), u.x),
             mix(hash(i + vec2(0.0,1.0)), hash(i + vec2(1.0,1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for(int i = 0; i < 4; i++) {
    v += a * noise(p);
    p *= 2.05;
    a *= 0.5;
  }
  return v;
}

vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * uSpeed / 8.0) * 6.2831853;
  vec2 tVec = vec2(cos(tLoop), sin(tLoop)) * 0.8;
  float bass = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tVec), fbm(p - tVec + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + tVec * 0.5),
                fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tVec * 0.5));
  float f = fbm(p + r);

  vec3 col = pal(f + length(q) * 0.3 + hueShift,
                 vec3(0.5, 0.45, 0.6),
                 vec3(0.5, 0.4, 0.5),
                 vec3(1.0, 1.0, 0.7),
                 vec3(0.1, 0.33, 0.67));

  vec2 eps = vec2(0.01, 0.0);
  float dfdx = (fbm(p + eps.xy + r) - f) / 0.01;
  float dfdy = (fbm(p + eps.yx + r) - f) / 0.01;
  vec3 norm = normalize(vec3(-dfdx, -dfdy, 0.5));
  float sheen = pow(max(dot(norm, normalize(vec3(0.5, 0.7, 1.0))), 0.0), 16.0) * uSheen;

  col += vec3(0.95, 0.98, 1.0) * sheen + bass * 0.25;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
