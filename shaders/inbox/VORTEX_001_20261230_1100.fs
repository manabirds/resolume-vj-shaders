/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Shear-torn logarithmic plasma filaments whirl down an off-axis conformal well, accelerating along taut corkscrew streamlines until they collapse into an incandescent central throat.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// Hash & 2D Simplex/Value Noise for plasma curl
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = dot(hash2(i) - 0.5, f);
  float b = dot(hash2(i + vec2(1.0, 0.0)) - 0.5, f - vec2(1.0, 0.0));
  float c = dot(hash2(i + vec2(0.0, 1.0)) - 0.5, f - vec2(0.0, 1.0));
  float d = dot(hash2(i + vec2(1.0, 1.0)) - 0.5, f - vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y) + 0.5;
}

float ridgedFBM(vec2 p) {
  float sum = 0.0;
  float amp = 0.5;
  for (int i = 0; i < 4; i++) {
    float n = noise(p);
    sum += pow(1.0 - abs(n * 2.0 - 1.0), 2.5) * amp;
    p *= 2.1;
    amp *= 0.5;
  }
  return sum;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  // Plunging off-center eye
  uv -= vec2(0.04, -0.03);
  
  float loopTime = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  // Log-polar conformal coordinate transformation
  float logR = log(max(r, 0.001)) * uSpiral;
  float corkscrew = logR - theta * uArms + loopTime * 2.0 + kick * 0.8;
  
  vec2 warpUV = vec2(cos(corkscrew), sin(corkscrew)) * 1.5;
  warpUV += vec2(logR * 0.4 - loopTime, theta * 0.5);
  
  float filament = ridgedFBM(warpUV + vec2(cos(loopTime), sin(loopTime)) * 0.5);
  float filament2 = ridgedFBM(warpUV * 2.0 - loopTime * 0.7);
  float combined = mix(filament, filament2, 0.45);
  
  // Inflow intensity and center glow compression
  float throatGlow = 0.06 / (r + 0.05) * (1.0 + kick * 1.5);
  float density = combined * smoothstep(1.2, 0.08, r) + throatGlow;
  
  // Gradient mapping: Cyan -> Sapphire -> Royal Violet -> Warm Gold
  vec3 cCyan = vec3(0.0, 0.85, 1.0);
  vec3 cSapphire = vec3(0.05, 0.2, 0.8);
  vec3 cViolet = vec3(0.55, 0.05, 0.9);
  vec3 cGold = vec3(1.0, 0.8, 0.2);
  
  vec3 col = mix(cSapphire * 0.3, cViolet, clamp(density * 0.8, 0.0, 1.0));
  col = mix(col, cCyan, clamp(pow(density, 1.8), 0.0, 1.0));
  col = mix(col, cGold, clamp(pow(density, 3.2), 0.0, 1.0));
  col += throatGlow * cCyan * 1.2;
  
  col *= uGlow;
  // Layer 4 rich tonemapping
  col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
