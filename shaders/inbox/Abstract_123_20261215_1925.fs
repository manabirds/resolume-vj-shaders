/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Saturation Domain-Warped Neon Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "flowDetail", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0) * colorSpread;
  vec3 d = vec3(0.00 + hueShift, 0.33 + hueShift, 0.67 + hueShift);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  vec2 tCirc = vec2(cos(ang), sin(ang)) * 0.75;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0) * (0.3 + 0.7 * audioBass);

  vec2 q = uv * warpScale;
  vec2 p = q;
  float v = 0.0;
  float w1 = sin(p.x + tCirc.x) + cos(p.y + tCirc.y);
  p += vec2(sin(p.y * 1.5 + tCirc.y * 1.5), cos(p.x * 1.5 + tCirc.x * 1.5));
  float w2 = sin(p.x * 1.8 - tCirc.y) * cos(p.y * 1.8 + tCirc.x);
  p += vec2(cos(p.y * 2.2 - tCirc.x * 1.2), sin(p.x * 2.2 + tCirc.y * 1.2)) * 0.5;
  float w3 = sin(length(p) * 2.5 - ang * 1.5 + beat);

  v = (w1 + w2 + w3) * 0.3333;
  float distVortex = length(uv) + v * 0.3;

  vec3 col = palette(distVortex + v * 0.5);
  col = mix(col, vec3(dot(col, vec3(0.299, 0.587, 0.114))), 1.0 - saturation);
  col += vec3(0.2, 0.8, 1.0) * exp(-length(uv) * 2.0) * beat * 0.6;
  col *= (0.7 + 0.5 * sin(v * 6.2831853 + ang)) * glowIntensity;

  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
