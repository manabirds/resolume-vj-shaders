/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Webs of brilliant optical light networks shift dynamically with sharp chromatic dispersion trails.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.1, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(audioBass + uAudioLow);

  vec2 p = uv * uScale;
  vec2 q = vec2(0.0);
  vec2 r = vec2(0.0);

  for (int j = 1; j < 4; j++) {
    float fj = float(j);
    p += vec2(sin(p.y + t * fj), cos(p.x - t * fj)) * 0.4 * uWarp;
  }

  float d = length(p);
  float caustic = pow(1.0 / (abs(sin(p.x) + cos(p.y)) + 0.05), uGlow);

  vec3 col = vec3(0.0);
  col.r += pow(1.0 / (abs(sin(p.x + uDispersion * 2.0) + cos(p.y)) + 0.05), uGlow);
  col.g += caustic;
  col.b += pow(1.0 / (abs(sin(p.x - uDispersion * 2.0) + cos(p.y)) + 0.05), uGlow);

  col *= (0.2 + bass * 0.8);
  col = col / (1.0 + col);

  gl_FragColor = vec4(col, 1.0);
}
