/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

float snoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(dot(hash2(i + vec2(0.0, 0.0)), f - vec2(0.0, 0.0)),
                 dot(hash2(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0)), u.x),
             mix(dot(hash2(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0)),
                 dot(hash2(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0)), u.x), u.y);
}

vec3 acesTonemap(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float sym = max(1.0, floor(uSymmetry));
  a = mod(a, 6.2831853 / sym) - 3.1415926 / sym;
  vec2 p = vec2(cos(a), sin(a)) * r * uScale;

  float audio = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  vec2 warp = vec2(snoise(p + tCircle), snoise(p + tCircle.yx + 2.3));
  p += warp * 0.45;

  float f = 0.0;
  float amp = 1.0;
  for(int i = 0; i < 4; i++) {
    float n = snoise(p + tCircle * (float(i) * 0.3 + 0.5));
    f += amp * (1.0 - abs(n));
    p *= 2.05;
    amp *= 0.5;
  }

  float arc = pow(clamp(f * 0.5, 0.0, 1.0), uTightness + audio * 6.0);
  float glow = pow(clamp(f * 0.4, 0.0, 1.0), 3.0) * 0.4;
  float beam = arc * 2.2 + glow;

  vec3 c1 = vec3(0.15, 0.65, 1.0);
  vec3 c2 = vec3(0.9, 0.25, 0.95);
  vec3 col = mix(c1, c2, 0.5 + 0.5 * sin(r * 5.0 - tLoop + hueShift * 6.28318));
  col *= beam;
  col += vec3(1.0, 1.0, 1.0) * pow(arc, 2.0) * 1.5;

  col = acesTonemap(col);
  float luma = max(col.r, max(col.g, col.b));
  col = mix(vec3(0.0), col, smoothstep(0.02, 0.08, luma));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
