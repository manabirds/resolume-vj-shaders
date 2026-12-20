/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Logarithmic Spiral Plasma Vortex",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uSpiral", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(17.1, 43.7))) * 53758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float ridgedFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    float n = noise(p);
    v += a * pow(1.0 - abs(n * 2.0 - 1.0), 2.5);
    p = p * 2.14;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kickSurge = pow(clamp(uAudioLow + audioBass * 0.7, 0.0, 1.0), 2.5);
  
  // Logarithmic spiral transformation
  float logR = log(max(r, 0.001)) * uSpiral;
  float spiralCoord = logR - theta * uArms + t * 2.0 + kickSurge * 1.5;
  
  // Rotating constant-octave Ridged FBM coordinate
  vec2 pNoise = vec2(spiralCoord * 0.35, theta * 2.0 - t);
  float plasma = ridgedFBM(pNoise);
  
  // Multi-arm spiral intensity
  float arms = cos(spiralCoord) * 0.5 + 0.5;
  float intensity = pow(arms * plasma, 1.4) * uGlow;
  
  // Core surge & energy falloff
  float core = 0.02 / (r + 0.015) * (1.0 + kickSurge * 2.5);
  float edgeFalloff = smoothstep(1.3, 0.2, r);
  
  // Palette mapping: Electric cyan -> Deep sapphire -> Royal violet -> Warm gold
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 sapphire = vec3(0.1, 0.2, 0.8);
  vec3 violet = vec3(0.6, 0.1, 0.9);
  vec3 gold = vec3(1.0, 0.85, 0.4);
  
  vec3 col = mix(sapphire, cyan, clamp(intensity * 1.5, 0.0, 1.0));
  col = mix(col, violet, clamp(plasma * 1.2 - 0.3, 0.0, 1.0));
  col = mix(col, gold, clamp(intensity * intensity * 0.8, 0.0, 1.0));
  col += gold * core;
  col *= edgeFalloff;
  
  // Tone compression
  col = col / (1.0 + col * 0.4);
  
  gl_FragColor = vec4(col, 1.0);
}
