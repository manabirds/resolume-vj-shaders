/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t, float shift) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(shift + 0.0, shift + 0.33, shift + 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmp + audioBass * 0.4;
  
  float tLoop = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop)) * 1.2;

  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  angle += twist * sin(r * 2.5 - tLoop);

  vec2 p = vec2(cos(angle), sin(angle)) * r * density;
  p += tCirc;

  float q = sin(p.x + sin(p.y + tLoop)) * cos(p.y + cos(p.x - tLoop));
  float w = cos(p.x * 1.5 - tLoop * 0.5) * sin(p.y * 1.5 + tLoop * 0.5);
  float field = 0.5 + 0.5 * (q + w);

  float val = sin(field * 3.14159265 + r * 2.0 - beatPulse);
  vec3 col = palette(field + r * 0.3, hueShift);
  col *= (0.7 + 0.6 * val) * glowIntensity;
  
  col += palette(field + 0.5, hueShift + 0.5) * pow(abs(val), 6.0) * 0.6;
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
