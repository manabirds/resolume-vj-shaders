/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant Neon Plasma Vortex with Domain Warping",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.8, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "turbulence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(0.9, 0.6, 0.3) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Vortex spiral
  float angle = a + twist * log(r + 0.05) - tCirc.x * 0.5;
  vec2 p = vec2(cos(angle), sin(angle)) * r;
  
  // Domain warping
  vec2 q = p;
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    q += vec2(
      sin(q.y * 3.0 * fi + tCirc.y * 1.5 + float(i)) / fi,
      cos(q.x * 3.0 * fi + tCirc.x * 1.5 - float(i)) / fi
    ) * (0.35 * turbulence);
  }
  
  float v = sin(q.x * 4.0 + q.y * 4.0);
  v += sin(length(q) * 6.0 - t * 2.0);
  v = 0.5 + 0.5 * (v * 0.5);
  
  // Audio energy dynamic modulation
  v += (audioMed + audioBass * 0.5) * 0.25 * sin(r * 12.0 - t * 4.0);
  
  vec3 col = pal(v * 1.5 + r * 0.6);
  col = pow(col, vec3(contrast));
  col += vec3(0.9, 0.2, 0.7) * pow(v, 4.0) * glowIntensity;
  
  // Ambient center vignette
  col *= smoothstep(1.5, 0.1, r);
  
  gl_FragColor = vec4(col, 1.0);
}
