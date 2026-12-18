/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.8, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 circ = vec2(cos(loopAngle), sin(loopAngle));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  float twist = vortexTwist * (1.0 - smoothstep(0.0, 1.5, r));
  a += twist + loopAngle * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r * scale;

  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * 1.5 + circ.x * fi + beat * 0.3) / fi,
      cos(p.x * 1.5 + circ.y * fi) / fi
    );
  }

  float f1 = sin(p.x * 2.0 + p.y * 2.0);
  float f2 = cos(p.x * 3.0 - p.y * 1.5 + loopAngle);
  float pattern = 0.5 + 0.5 * (f1 * f2);
  pattern = pow(pattern, contrast);

  vec3 colA = primaryColor.rgb;
  vec3 colB = accentColor.rgb;
  vec3 neon = mix(colA, colB, 0.5 + 0.5 * sin(pattern * 3.141592 + hueShift * 6.2831853));
  vec3 glow = (colA + colB) * 0.5 * pow(pattern, 3.0) * glowIntensity;
  vec3 finalColor = neon * pattern + glow;
  finalColor *= smoothstep(0.0, 0.15, r);

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
