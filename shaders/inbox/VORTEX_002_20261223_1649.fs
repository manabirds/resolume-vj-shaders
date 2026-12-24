/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Full-frame logarithmic spiral plasma vortex with ridged noise filaments.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
  vec2 i = floor(p); vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow) * 1.5 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms + loopT * 2.0;

  float fbm = 0.0;
  float ampSum = 0.0;
  vec2 np = vec2(spiralCoord, r * 4.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float n = noise(np + vec2(cos(loopT + fi), sin(loopT + fi)));
    float ridge = pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    fbm += ridge * (1.0 / exp2(fi));
    ampSum += (1.0 / exp2(fi));
    np *= 2.0;
  }
  fbm /= ampSum;

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colSapphire = vec3(0.05, 0.1, 0.5);
  vec3 colViolet = vec3(0.65, 0.0, 0.85);
  vec3 colGold = vec3(1.0, 0.8, 0.2);

  vec3 col = mix(colSapphire, colViolet, fbm);
  col = mix(col, colCyan, pow(fbm, 2.0));
  col += colGold * pow(fbm, 4.0) * (1.0 + kick * 1.5);

  float centerPulse = exp(-r * 4.0) * (2.0 + kick * 2.5);
  col += vec3(0.85, 0.95, 1.0) * centerPulse;
  col *= uGlow;
  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
