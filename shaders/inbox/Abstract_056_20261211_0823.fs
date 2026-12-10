/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexArms", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "plasmaTurbulence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0 + hueShift, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float swirl = a * vortexArms + sin(loopT) * 1.5 - r * 5.0;
  vec2 p = vec2(cos(swirl), sin(swirl)) * r * 2.0;
  
  float f = sin(p.x * 3.0 + loopT) * cos(p.y * 3.0 - loopT);
  p += vec2(cos(f * plasmaTurbulence + loopT), sin(f * plasmaTurbulence - loopT));
  f += 0.5 * sin(length(p) * 4.0 - loopT * 2.0);
  
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  float energy = abs(sin(f * 3.14159 + pulse));
  
  vec3 col = palette(energy + r * 0.6 + loopT * 0.1);
  col = mix(vec3(dot(col, vec3(0.3))), col, saturation);
  col *= (energy * 0.8 + 0.35) * bloomPower;
  col += (0.012 / (r + 0.02)) * vec3(0.2, 0.8, 1.0) * (0.5 + pulse);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
