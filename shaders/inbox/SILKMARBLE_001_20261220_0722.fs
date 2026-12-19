/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Silk Marble Opal Flow",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t, float h) {
  vec3 a = vec3(0.35, 0.25, 0.45);
  vec3 b = vec3(0.55, 0.45, 0.55);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.33, 0.67) + h;
  return a + b * cos(6.2831853 * (c * t + d));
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
  float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 5; i++) {
    v += a * noise(p);
    p = rot * p * 2.05;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.75;
  float beatPulse = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tCirc), fbm(p + vec2(5.2, 1.3) - tCirc));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(1.7, 9.2) + tCirc.yx),
                fbm(p + uWarpDepth * q + vec2(8.3, 2.8) - tCirc.yx));
  float f = fbm(p + r * (1.0 + beatPulse * 0.4));

  float pat = clamp(f * 1.3 + length(q) * 0.4 - length(r) * 0.3, 0.0, 1.0);
  vec3 col = palette(pat, hueShift);

  vec2 eps = vec2(0.008, 0.0);
  float dfx = fbm(p + eps.xy + r) - fbm(p - eps.xy + r);
  float dfy = fbm(p + eps.yx + r) - fbm(p - eps.yx + r);
  vec3 n = normalize(vec3(-dfx, -dfy, 0.15));
  vec3 lDir = normalize(vec3(cos(t), sin(t), 0.8));
  float spec = pow(max(dot(n, lDir), 0.0), 16.0) * uSheen;
  col += vec3(0.9, 0.95, 1.0) * spec * (1.0 + beatPulse * 1.5);

  col = mix(col, vec3(0.05, 0.02, 0.1), smoothstep(0.9, 1.6, length(uv)));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
