/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserCount", "TYPE": "float", "DEFAULT": 9.0, "MIN": 3.0, "MAX": 21.0 },
    { "NAME": "fanSpread", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
float laserLine(vec2 p, vec2 a, vec2 b, float w) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  float d = length(pa - ba * h);
  return w / (d * d * 160.0 + 0.001);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float bass = 1.0 + audioBass * 0.6;
  vec2 p = uv;
  p.x = abs(p.x); // Perfect X-mirror symmetry
  
  vec3 col = vec3(0.0);
  vec2 origin = vec2(0.0, -0.65);
  
  // Sweep laser angles seamlessly
  float totalLasers = floor(laserCount);
  for(float i = 0.0; i < 21.0; i++) {
    if(i >= totalLasers) break;
    float frac = i / (totalLasers - 1.0);
    float angle = mix(0.15, fanSpread, frac) + sin(t + frac * 3.1415) * 0.12;
    vec2 target = origin + vec2(sin(angle), cos(angle)) * 2.5;
    
    float beam = laserLine(p, origin, target, 0.02 * bass);
    vec3 beamCol = mix(primaryColor.rgb, secondaryColor.rgb, frac);
    col += beamCol * beam * glowIntensity * 0.28;
  }
  
  // Volumetric concert haze
  float haze = exp(-length(p - vec2(0.0, -0.3)) * 1.6) * fogDensity * (0.8 + 0.4 * tCirc.x);
  col += mix(secondaryColor.rgb, primaryColor.rgb, p.y + 0.5) * haze * 0.35;
  
  // Stage origin focal core flare
  float core = 0.04 / (length(p - origin) + 0.02) * (1.0 + audioMed);
  col += vec3(1.0) * core * 0.8;
  
  // Hue shift adjustment
  if(hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
      cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
      sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rot * col, 0.0, 1.5);
  }
  
  col = col / (1.0 + col * 0.6); // Soft highlight compression
  gl_FragColor = vec4(col, 1.0);
}
