/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t)) * 0.7;
  float audioMod = audioMed * 0.2 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * 0.15;

  vec2 q = uv * complexity;
  vec2 w1 = vec2(
    sin(q.x + tCirc.x + sin(q.y * 1.5 + tCirc.y)),
    cos(q.y + tCirc.y + cos(q.x * 1.5 + tCirc.x))
  ) * warpStrength;

  vec2 w2 = vec2(
    sin(q.y + w1.y + tCirc.x * 1.4),
    cos(q.x + w1.x + tCirc.y * 1.4)
  ) * (warpStrength + audioMod);

  float f = sin(w2.x * 2.5 + w2.y * 2.5 + tCirc.x);
  f = 0.5 + 0.5 * f;

  vec3 cA = vec3(0.5, 0.5, 0.5);
  vec3 cB = vec3(0.5, 0.5, 0.5);
  vec3 cC = vec3(1.0, 1.0, 1.0);
  vec3 cD = vec3(colorCycle, colorCycle + 0.33, colorCycle + 0.67);
  
  vec3 col = palette(f + length(w1) * 0.25, cA, cB, cC, cD);
  col = mix(vec3(dot(col, vec3(0.299, 0.587, 0.114))), col, saturation);

  // Add luminous iridescent rim highlights
  float rim = pow(f, 4.0) * 1.5;
  col += vec3(0.2, 0.9, 1.0) * rim * glow;

  col *= 0.85;
  gl_FragColor = vec4(col, 1.0);
}
