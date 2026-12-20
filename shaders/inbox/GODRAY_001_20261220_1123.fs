/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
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
    p *= 2.02;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 lightSrc = vec2(uAngle * 0.8 + 0.1 * tCircle.x, 0.85 + 0.05 * tCircle.y);
  vec2 dRay = uv - lightSrc;
  float r = length(dRay);
  float theta = atan(dRay.y, dRay.x);

  float rayHarms = sin(theta * uRayDensity + tCircle.x * 2.0)
                 + 0.5 * sin(theta * (uRayDensity * 2.0 + 1.0) - tCircle.y * 2.0);
  float rayVal = pow(max(0.5 + 0.5 * rayHarms, 0.0), 3.0);
  float rayFalloff = 1.0 / (1.0 + r * 2.2);

  vec2 smokeCoord = uv * 2.2 + vec2(tCircle.x * 0.3, tCircle.y * 0.3);
  float smoke = fbm(smokeCoord) * uHaze;

  float beam = rayVal * rayFalloff * (0.6 + 0.8 * smoke);
  beam *= (1.0 + kick * 1.5) * glowIntensity;

  vec3 colIndigo = vec3(0.03, 0.04, 0.15);
  vec3 colSapphire = vec3(0.05, 0.35, 0.85);
  vec3 colCyan = vec3(0.1, 0.85, 0.95);
  vec3 colGold = vec3(1.0, 0.92, 0.75);

  vec3 col = colIndigo;
  col = mix(col, colSapphire, clamp(beam * 1.4, 0.0, 1.0));
  col = mix(col, colCyan, clamp(pow(beam, 1.8), 0.0, 1.0));
  col = mix(col, colGold, clamp(pow(beam, 3.2), 0.0, 1.0));

  if (hueShift > 0.001) {
    col = fract(col + hueShift);
  }
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
