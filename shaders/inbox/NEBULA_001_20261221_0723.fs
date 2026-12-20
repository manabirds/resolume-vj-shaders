/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Ionized Deep Space Nebula and Stardust [Layer4 / Main Visual]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

float hash21(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }

float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0, a = 0.5;
  mat2 r = rot(0.55);
  for (int i = 0; i < 5; ++i) {
    v += a * noise(p);
    p = r * p * 2.02;
    a *= 0.5;
  }
  return v;
}

vec3 palette(float t) {
  vec3 a = vec3(0.08, 0.05, 0.18);
  vec3 b = vec3(0.45, 0.35, 0.55);
  vec3 c = vec3(1.0, 0.8, 1.0);
  vec3 d = vec3(0.12, 0.45, 0.80);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.785398163;
  vec2 timeCirc = vec2(cos(tLoop), sin(tLoop)) * 0.8;
  float audioKick = shapeAudio(uAudioLow);

  vec2 p = uv * uScale + timeCirc;
  float baseGas = fbm(p) * uDensity;
  float ridge = fbm(p * 1.6 + vec2(2.3, -1.8) + timeCirc * 0.5);
  float filament = pow(1.0 - abs(ridge * 2.0 - 1.0), 3.0) * 1.4;

  float totalEnergy = baseGas * 0.6 + filament * 0.8;
  vec3 col = palette(totalEnergy * 0.4 + 0.1);
  col += vec3(0.0, 0.7, 1.0) * filament * 0.6;
  col += vec3(1.0, 0.8, 0.3) * pow(filament, 2.5) * (1.0 + audioKick * 2.0);

  vec2 starGrid = fract(uv * 32.0 * uScale) - 0.5;
  vec2 starId = floor(uv * 32.0 * uScale);
  float starH = hash21(starId);
  if (starH > 0.88) {
    float starD = length(starGrid);
    float starGlow = smoothstep(0.08 * uStarfield, 0.0, starD) * (starH - 0.88) * 8.0;
    col += vec3(0.9, 0.95, 1.0) * starGlow;
  }

  gl_FragColor = vec4(col, 1.0);
}
