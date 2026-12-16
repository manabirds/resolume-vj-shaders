/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Plasma Vortex Abstract Flow",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "turbDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReact", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 pal(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop));

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioReact * (1.0 + audioBass);

  // Domain warp coordinates
  vec2 p = uv * turbDensity;
  p += vec2(sin(p.y + tCirc.x * 2.0), cos(p.x + tCirc.y * 2.0)) * 0.7;
  p += vec2(sin(r * vortexTwist - tLoop + beat * 0.8), cos(a * 3.0 + tLoop));

  float f1 = sin(p.x * 1.5 + sin(p.y + tCirc.x));
  float f2 = cos(p.y * 1.5 + cos(p.x + tCirc.y));
  float field = 0.5 + 0.5 * sin(f1 * f2 * 4.0 + tLoop + beat * 1.2);

  float plasmaRidge = 1.0 - abs(field * 2.0 - 1.0);
  plasmaRidge = pow(plasmaRidge, 2.5) * 1.8;

  // Iridescent neon palette
  vec3 col = pal(field + hueShift + r * 0.25,
                 vec3(0.5, 0.5, 0.5),
                 vec3(0.5, 0.5, 0.5),
                 vec3(1.0, 1.0, 1.0),
                 vec3(0.0, 0.33, 0.67));

  col *= (plasmaRidge * glowIntensity + 0.25);
  col += vec3(0.1, 0.0, 0.2) * (1.0 - smoothstep(0.0, 1.0, r)); // Core ambiance

  // Vignette & tone curve
  col *= smoothstep(1.5, 0.3, r);
  col = col / (1.0 + col * 0.7);

  gl_FragColor = vec4(col, 1.0);
}
