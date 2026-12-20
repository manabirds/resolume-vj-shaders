/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Volumetric Crepuscular God Rays",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(15.7, 39.3))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), u.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
}

float smokeFBM(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 3; i++) {
    v += a * noise(p);
    p = p * 2.1 + vec2(0.8, 1.3);
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  float flash = pow(clamp(uAudioLow + audioBass * 0.7, 0.0, 1.0), 2.5);
  
  // Virtual light source placed above top edge
  vec2 lightPos = vec2(uAngle * 0.8, 0.75);
  vec2 rayVec = uv - lightPos;
  float r = length(rayVec);
  float theta = atan(rayVec.y, rayVec.x);
  
  // Angular light shaft density
  float shafts = sin(theta * uRayDensity + tCircle.x * 0.8) * 0.5 + 0.5;
  shafts += sin(theta * (uRayDensity * 1.63) - tCircle.y * 1.1) * 0.3;
  shafts = pow(max(shafts, 0.0), 2.2);
  
  // Radial distance falloff
  float radialFalloff = exp(-r * 1.4);
  
  // Atmospheric haze smoke
  vec2 smokeUV = uv * 2.0 + vec2(tCircle.x * 0.2, tCircle.y * 0.15);
  float smoke = smokeFBM(smokeUV) * uHaze;
  
  float beamIntensity = shafts * radialFalloff * (0.6 + smoke * 0.7) * (1.0 + flash * 1.8);
  
  // Source burst
  float sourceGlow = 0.03 / (r + 0.02) * (0.8 + flash * 1.2);
  
  // Gradient: Deep indigo -> Sapphire -> Electric cyan -> Warm white-gold
  vec3 indigo = vec3(0.08, 0.06, 0.25);
  vec3 cyan = vec3(0.1, 0.75, 1.0);
  vec3 goldWhite = vec3(1.0, 0.95, 0.8);
  
  vec3 col = indigo * (0.3 + radialFalloff * 0.7);
  col += cyan * beamIntensity * 1.8;
  col += goldWhite * sourceGlow;
  
  // Tone mapping
  col = col / (1.0 + col * 0.4);
  
  gl_FragColor = vec4(col, 1.0);
}
