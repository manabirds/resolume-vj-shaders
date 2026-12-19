/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Cosmic Nebula Filaments",
  "DESCRIPTION": "Deep space nebula clouds, ionized filaments, and stardust",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash12(i);
  float b = hash12(i + vec2(1.0, 0.0));
  float c = hash12(i + vec2(0.0, 1.0));
  float d = hash12(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p, mat2 rot) {
  float v = 0.0, a = 0.5;
  for (int i = 0; i < 5; i++) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float lowHit = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  vec2 p = uv * uScale + vec2(cos(loopT), sin(loopT)) * 0.4;

  float baseGas = fbm(p, rot) * uDensity;
  float filamentNoise = fbm(p * 2.0 + vec2(baseGas, -baseGas), rot);
  float filaments = pow(1.0 - abs(filamentNoise * 2.0 - 1.0), 3.0);

  // Lightweight stardust
  vec2 starGrid = floor(uv * 60.0);
  float starHash = hash12(starGrid);
  float star = step(0.97, starHash) * pow(sin(loopT * 3.0 + starHash * 6.283) * 0.5 + 0.5, 4.0) * uStarfield;

  vec3 deepIndigo = vec3(0.04, 0.02, 0.12);
  vec3 royalViolet = vec3(0.45, 0.10, 0.75);
  vec3 ionizedCyan = vec3(0.10, 0.85, 0.95);
  vec3 warmGold = vec3(1.0, 0.8, 0.4);

  vec3 col = deepIndigo + royalViolet * baseGas;
  col = mix(col, ionizedCyan, filaments * 0.85);
  col += warmGold * (filaments * filaments * 1.5 + star);
  col *= 1.0 + lowHit * 0.7;

  // Hue shift
  col = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + hueShift * 6.283 + col * 2.5);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
