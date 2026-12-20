/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual Loop] Flowing silk and opal marble textures with two-stage domain warping",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  v += 0.5000 * noise(p); p *= 2.02;
  v += 0.2500 * noise(p); p *= 2.03;
  v += 0.1250 * noise(p); p *= 2.01;
  v += 0.0625 * noise(p);
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tVec = vec2(cos(t), sin(t)) * 0.7;
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tVec), fbm(p + vec2(5.2, 1.3) - tVec));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + tVec * 0.5),
                fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tVec * 0.5));
  float f = fbm(p + r);

  vec3 colA = vec3(0.08, 0.04, 0.22);
  vec3 colB = vec3(0.15, 0.45, 0.75);
  vec3 colC = vec3(0.10, 0.90, 0.85);
  vec3 colD = vec3(1.00, 0.82, 0.88);

  vec3 col = mix(colA, colB, clamp(f * f * 3.5, 0.0, 1.0));
  col = mix(col, colC, clamp(length(q), 0.0, 1.0));
  col = mix(col, colD, clamp(r.x, 0.0, 1.0));

  vec2 eps = vec2(0.01, 0.0);
  float dfx = fbm(p + eps.xy + r) - f;
  float dfy = fbm(p + eps.yx + r) - f;
  vec3 n = normalize(vec3(-dfx, -dfy, 0.08));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float specular = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  col += vec3(1.0, 0.95, 0.9) * specular * uSheen * (1.0 + kick * 1.5);

  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(col, 1.0);
}
