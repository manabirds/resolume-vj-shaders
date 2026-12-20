/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Ionized Deep Space Nebula",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float fbm(vec2 p, vec2 c) {
  float v = 0.0, a = 0.5;
  mat2 rot = mat2(c.x, c.y, -c.y, c.x);
  for (int i = 0; i < 4; i++) {
    v += a * sin(p.x * 2.0 + sin(p.y * 2.0));
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 rotT = vec2(cos(t), sin(t));
  float audioB = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.4;

  vec2 p = uv * uScale;
  float baseGas = fbm(p, rotT) * uDensity;
  float filaments = pow(1.0 - abs(fbm(p * 1.8 + rotT * 0.3, rotT)), 3.0) * 1.6;

  vec2 starGrid = floor(uv * 120.0);
  float star = pow(hash12(starGrid), 40.0) * uStarfield * 2.5;

  vec3 gasCol = mix(vec3(0.04, 0.02, 0.15), vec3(0.1, 0.6, 0.8), clamp(baseGas, 0.0, 1.0));
  vec3 filCol = vec3(0.95, 0.45, 0.8) * filaments * (1.0 + audioB * 2.0);
  vec3 col = gasCol + filCol + vec3(star);
  gl_FragColor = vec4(col, 1.0);
}
