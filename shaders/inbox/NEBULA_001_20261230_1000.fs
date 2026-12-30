/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous ionized gas filaments shear slowly along a sweeping diagonal cosmic rift, threading radiant stardust clusters through velvety dark absorption lanes across the full frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise2D(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  float val = 0.0, amp = 0.5;
  for (int i = 0; i < 5; i++) {
    val += amp * noise2D(p);
    p = rot * p * 2.02;
    amp *= 0.5;
  }
  return val;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  vec2 shear = vec2(sin(p.y * 0.5 + t), cos(p.x * 0.5 + t * 0.7)) * 0.4;
  vec2 warpedP = p + shear;
  float baseGas = fbm(warpedP + vec2(t * 0.2, 0.0)) * uDensity;
  float ridge = fbm(warpedP * 1.8 - vec2(0.0, t * 0.3));
  float filaments = pow(1.0 - abs(ridge * 2.0 - 1.0), 3.0);
  vec3 cDeep = vec3(0.03, 0.02, 0.1);
  vec3 cViolet = vec3(0.4, 0.1, 0.65);
  vec3 cCyan = vec3(0.05, 0.85, 0.95);
  vec3 cGold = vec3(1.0, 0.7, 0.25);
  vec3 col = mix(cDeep, cViolet, smoothstep(0.3, 0.9, baseGas));
  col = mix(col, cCyan, filaments * 0.9);
  col = mix(col, cGold, pow(filaments, 4.0) * (0.8 + kick * 1.5));
  vec2 starGrid = p * 18.0;
  vec2 sId = floor(starGrid);
  float starHash = hash21(sId);
  if (starHash > 0.96) {
    float starDist = length(fract(starGrid) - 0.5);
    float starGlow = exp(-starDist * 16.0) * uStarfield * (starHash - 0.96) * 25.0;
    col += vec3(0.9, 0.95, 1.0) * starGlow;
  }
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
