/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(27.1, 71.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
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

vec3 inferno(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.01, 0.02, 0.15);
  vec3 c1 = vec3(0.4, 0.05, 0.5);
  vec3 c2 = vec3(0.85, 0.2, 0.2);
  vec3 c3 = vec3(1.0, 0.65, 0.0);
  vec3 c4 = vec3(1.0, 1.0, 0.8);
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.5)  return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 warp = vec2(fbm(p + tCirc), fbm(p - tCirc));
  float wave = sin(p.x * 2.0 + warp.y * 3.0 + tCirc.x)
             * cos(p.y * 2.0 + warp.x * 3.0 + tCirc.y);
  float field = 0.5 + 0.5 * wave;
  field = mix(field, fbm(p + warp * 1.5), 0.45);
  field += uHeatBias + kick * 0.25;
  field = clamp(field, 0.0, 1.0);

  float iso = abs(fract(field * 10.0) - 0.5);
  float contour = 1.0 - smoothstep(0.0, 0.08, iso);

  vec3 col = inferno(field);
  col += vec3(1.0) * contour * uContourBoost;
  col *= glowIntensity;

  if (hueShift > 0.001) {
    col = fract(col + hueShift);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
