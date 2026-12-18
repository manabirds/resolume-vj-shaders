/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

vec3 cosPalette(float t, float shift) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(shift, shift + 0.28, shift + 0.62);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioLow + audioBass * 0.7, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed * 0.125, 1.0) * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop)) * 0.6;

  vec2 p = uv * uScale;
  mat2 m = mat2(0.8, -0.6, 0.6, 0.8);
  
  float fbm = 0.0;
  float amp = 0.5;
  vec2 q = p + tCircle;
  for (int i = 0; i < 5; i++) {
    fbm += amp * noise(q);
    q = m * q * 2.02 + tCircle * 0.3;
    amp *= 0.5;
  }

  float ridge = 0.0;
  amp = 0.55;
  vec2 w = p * 1.5 - tCircle * 0.8;
  for (int j = 0; j < 4; j++) {
    float n = noise(w);
    ridge += amp * pow(1.0 - abs(n * 2.0 - 1.0), 3.0);
    w = m * w * 2.15;
    amp *= 0.48;
  }

  float gas = clamp((fbm * uDensity + ridge * 0.85) * (1.0 + audioKick * 0.5), 0.0, 2.5);
  vec3 col = cosPalette(gas * 0.5 + length(uv) * 0.3, hueShift) * gas * 0.8;

  vec2 sGrid = uv * 32.0;
  vec2 sId = floor(sGrid);
  float sRnd = hash21(sId);
  float star = smoothstep(0.96, 1.0, sRnd) * pow(sin(tLoop * 3.0 + sRnd * 30.0) * 0.5 + 0.5, 4.0);
  col += vec3(0.9, 0.95, 1.0) * star * uStarfield * 2.0;

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
