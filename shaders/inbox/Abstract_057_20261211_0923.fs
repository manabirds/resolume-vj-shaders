/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation psychedelic domain-warped neon plasma vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "plasmaContrast", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "fluidTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  
  vec2 p = uv * swirlDensity;
  for(int i = 1; i <= 3; i++) {
    float fi = float(i);
    p.x += (0.4 / fi) * sin(fi * 2.0 * p.y + t + beat) + cos(t * 0.5);
    p.y += (0.4 / fi) * cos(fi * 2.0 * p.x - t + beat) + sin(t * 0.5);
  }
  
  float v = sin(p.x * fluidTwist + sin(p.y * fluidTwist + t)) * 0.5 + 0.5;
  v = pow(v, plasmaContrast);
  
  vec3 col = hsv2rgb(vec3(fract(v * 0.8 + t * 0.1 + hueShift), colorSaturation, 1.0));
  col = mix(vec3(0.04, 0.02, 0.08), col, smoothstep(0.1, 0.9, v));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
