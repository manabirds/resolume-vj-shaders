/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowLevel", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.2, 0.05, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  float spiral = angle + r * vortexTwist - t * 0.8;

  vec2 q = vec2(cos(spiral), sin(spiral)) * r * 2.0;
  float v = 0.0;
  v += sin(q.x * 3.0 + tCirc.x * 2.0 + beat);
  v += sin(q.y * 3.5 + tCirc.y * 2.0);
  v += cos((q.x + q.y) * 2.0 + tCirc.x);

  vec3 plasma = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + v * colorSaturation + hueShift * 6.283 + t * 0.5);
  vec3 col = mix(coreColor.rgb, plasma, smoothstep(0.08, 0.85, r));
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(1.0 - r * 1.5, 0.0, 1.0), 3.0) * (0.8 + 0.5 * beat);

  col *= glowLevel;
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
