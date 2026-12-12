/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "energyBoost", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.7 + 0.3);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float spiral = a + r * vortexTwist - tLoop * 2.0;
  vec2 p = vec2(cos(spiral), sin(spiral)) * r * 3.5;

  // Domain Warped Plasma
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(sin(p.y * 1.8 + tLoop + fi), cos(p.x * 1.8 - tLoop * 0.8 + fi)) * 0.6;
  }

  float v = sin(p.x + p.y + tLoop) + sin(p.x * 1.5 - tLoop * 1.2);
  v = 0.5 + 0.5 * sin(v * 3.14159265 + hueShift * 6.2831853);

  vec3 col1 = vec3(0.05, 0.95, 1.0); // Electric Cyan
  vec3 col2 = vec3(1.0, 0.05, 0.75); // Hot Pink
  vec3 col3 = vec3(0.9, 0.85, 0.1);  // Acid Yellow

  vec3 col = mix(col1, col2, smoothstep(0.2, 0.7, v));
  col = mix(col, col3, smoothstep(0.7, 1.0, v) * 0.7);
  col *= (0.8 + 0.5 * glowPower) * (1.0 + beat * energyBoost);

  // Vortex eye dark center & neon rim
  float eye = smoothstep(0.05, 0.45, r);
  float rim = (0.015 * glowPower) / (abs(r - 0.15) + 0.02);
  col = col * eye + col2 * rim;

  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
