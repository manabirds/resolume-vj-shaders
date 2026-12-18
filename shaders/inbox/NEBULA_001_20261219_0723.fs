/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0,0.0)), hash21(i + vec2(1.0,0.0)), u.x),
             mix(hash21(i + vec2(0.0,1.0)), hash21(i + vec2(1.0,1.0)), u.x), u.y);
}

float fbm(vec2 p, vec2 tC) {
  float v = 0.0;
  float a = 0.5;
  mat2 r = rot(0.55 + tC.x * 0.1);
  for (int i = 0; i < 5; i++) {
    v += a * noise(p + tC);
    p = r * p * 2.02 + vec2(1.2, 3.4);
    a *= 0.5;
  }
  return v;
}

vec3 palette(float t) {
  vec3 a = vec3(0.08, 0.05, 0.15);
  vec3 b = vec3(0.65, 0.45, 0.55);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.1, 0.33, 0.67) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime)) * 0.6;
  
  vec2 p = uv * uScale;
  float gas = fbm(p * 0.9, tCirc);
  float detail = fbm(p * 1.8 + vec2(3.1, 1.7), -tCirc * 0.8);
  
  float filaments = pow(1.0 - abs(detail * 2.0 - 1.0), 3.0);
  float nebulaVal = clamp(gas * uDensity + filaments * 0.85, 0.0, 3.0);
  
  vec3 col = palette(nebulaVal * 0.6 + length(uv) * 0.25);
  col += vec3(0.1, 0.8, 1.0) * filaments * 0.6;
  
  float audioBst = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 1.5;
  col += vec3(1.0, 0.6, 0.2) * pow(gas, 2.5) * audioBst;
  
  vec2 starGrid = p * 18.0;
  vec2 id = floor(starGrid);
  float h = hash21(id);
  float star = smoothstep(0.96, 1.0, h) * (0.6 + 0.4 * sin(loopTime * 3.0 + h * 31.0));
  col += vec3(1.0, 0.95, 0.85) * star * uStarfield;
  
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
