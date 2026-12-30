/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged plasma discharge filaments crackle across wide obsidian negative space, branching into incandescent corona veins between distant high-voltage poles.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
             mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFbm(vec2 p, float t) {
  float sum = 0.0;
  float amp = 1.0;
  vec2 shift = vec2(cos(t), sin(t));
  for (int i = 0; i < 4; i++) {
    float n = vnoise(p + shift * float(i + 1) * 0.4);
    sum += (1.0 - abs(n * 2.0 - 1.0)) * amp;
    p = p * 2.1 + vec2(1.7, 9.2);
    amp *= 0.5;
  }
  return sum;
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float ang = atan(uv.y, uv.x);
  float r = length(uv);
  
  float symSector = 6.2831853 / max(uSymmetry, 1.0);
  ang = mod(ang + symSector * 0.5, symSector) - symSector * 0.5;
  vec2 pSym = vec2(cos(ang), sin(ang)) * r * uScale;
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 warp = vec2(sin(pSym.y * 3.0 + tLoop * 2.0), cos(pSym.x * 3.0 + tLoop * 1.5)) * 0.4;
  float ridge = ridgedFbm(pSym + warp, tLoop);
  
  float filament = 1.0 - smoothstep(0.0, 0.18, abs(ridge - 1.15));
  filament = pow(filament, uTightness * 0.5);
  filament += pow(1.0 - smoothstep(0.0, 0.08, abs(ridge - 1.3)), uTightness) * 1.8;
  
  vec3 col = vec3(0.15, 0.55, 1.0) * filament * (1.2 + audioKick * 3.0);
  col += vec3(0.8, 0.95, 1.0) * pow(filament, 2.5) * 2.0;
  
  col *= smoothstep(0.05, 0.25, r); 
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
