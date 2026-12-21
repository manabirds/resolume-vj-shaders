/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Deep space nebula ionized gas filaments and stardust loop for full-frame immersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) { return mat2(cos(a), -sin(a), sin(a), cos(a)); }

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float fbm(vec2 p, float t) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = rot2D(0.45);
  vec2 shift = vec2(cos(t), sin(t)) * 0.5;
  for (int i = 0; i < 5; i++) {
    v += a * sin(p.x + shift.x) * cos(p.y + shift.y);
    p = rot * p * 2.02 + shift;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow + audioBass * 0.8, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  float gas = fbm(p, tLoop) * uDensity;
  float ridge = pow(1.0 - abs(gas), 3.0) * (1.2 + kick * 0.8);
  
  vec2 starGrid = floor(uv * 70.0);
  float starRnd = hash21(starGrid);
  float star = step(0.985, starRnd) * pow(starRnd, 16.0) * uStarfield * 1.8;
  
  vec3 deepIndigo = vec3(0.04, 0.02, 0.12);
  vec3 cyanGas = vec3(0.0, 0.7, 0.9);
  vec3 goldFilament = vec3(1.0, 0.6, 0.2);
  
  vec3 col = deepIndigo + cyanGas * smoothstep(-0.3, 0.7, gas) * 0.6;
  col += goldFilament * ridge * 0.9;
  col += vec3(star);
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
