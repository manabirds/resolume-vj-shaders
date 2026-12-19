/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep Space Nebula Clouds & Ionized Gas Filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

vec3 cosPalette(float t) {
  vec3 a = vec3(0.5, 0.4, 0.6);
  vec3 b = vec3(0.5, 0.5, 0.4);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.1 + hueShift, 0.5, 0.8);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTau = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  vec2 tCirc = vec2(cos(loopTau), sin(loopTau)) * 0.4;
  float lowReact = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale + tCirc;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);

  // Base gas FBM
  float gas = 0.0;
  float amp = 0.5;
  vec2 q = p;
  for (int i = 0; i < 4; i++) {
    gas += amp * noise(q);
    q = rot * q * 2.02 + tCirc * 0.5;
    amp *= 0.5;
  }

  // Ionized edge filaments
  float filaments = 0.0;
  amp = 0.6;
  q = p * 1.5 - tCirc * 0.8;
  for (int j = 0; j < 4; j++) {
    float n = noise(q);
    filaments += amp * pow(1.0 - abs(n * 2.0 - 1.0), 3.0);
    q = rot * q * 2.15;
    amp *= 0.52;
  }

  float totalDensity = (gas * uDensity + filaments * 1.1) * (1.0 + lowReact * 0.8);
  vec3 col = cosPalette(totalDensity * 0.7 + length(uv) * 0.3) * totalDensity;

  // Stardust field using grid hash
  vec2 starUV = uv * 35.0;
  vec2 starId = floor(starUV);
  vec2 starF = fract(starUV) - 0.5;
  float starRnd = hash21(starId);
  float starDist = length(starF - (vec2(starRnd, hash21(starId + 9.1)) - 0.5) * 0.7);
  float star = smoothstep(0.08, 0.0, starDist) * step(0.85, starRnd) * uStarfield;
  col += vec3(0.9, 0.95, 1.0) * star * (0.8 + 0.4 * sin(loopTau * 3.0 + starRnd * 10.0));

  // Ionized core highlight
  col += vec3(0.1, 0.7, 1.0) * pow(filaments, 4.0) * 1.5;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
