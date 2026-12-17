/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uColorVibe", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * 2.2;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    p.x += (0.35 / fi) * sin(fi * 2.0 * p.y + t + tCircle.x * 0.5) * uTurbulence;
    p.y += (0.35 / fi) * cos(fi * 2.0 * p.x + t + tCircle.y * 0.5) * uTurbulence;
  }

  float len = length(p);
  float flow = sin(p.x * 2.5 + p.y * 2.5 + t);

  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
  vec3 col = palette(len * 0.4 + flow * 0.25, a, b, c, d) * uColorVibe;

  float audioPulse = pow(clamp(audioMed, 0.0, 1.0), 2.2) * 0.5;
  col += vec3(0.1, 0.8, 0.9) * pow(clamp(1.0 - abs(flow), 0.0, 1.0), 4.0) * (1.0 + audioPulse);

  col = mix(vec3(dot(col, vec3(0.333))), col, uSaturation);
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
