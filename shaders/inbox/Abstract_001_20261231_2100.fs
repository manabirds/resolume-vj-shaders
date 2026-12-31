/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Vibrant neon plasma vortexes spin rapidly outward, weaving high-saturation iridescent liquid ribbons across space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioMod = shapeAudio(uAudioHigh);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float logR = log(r + 0.1) * uScale + t;
  float angleWarp = theta + logR * uSwirl + sin(t * 0.5);

  vec2 p = vec2(sin(angleWarp), cos(angleWarp)) * r;
  float plasma = sin(p.x * 6.0 + t) * cos(p.y * 6.0 - t);

  vec3 col = 0.5 + 0.5 * cos(6.28318 * (plasma * vec3(1.0, 1.2, 1.4) + vec3(0.0, 0.33, 0.67) + t * 0.1));
  col *= (1.0 / (r + 0.2)) * uGlow * (1.0 + audioMod * 0.5);

  gl_FragColor = vec4(col, 1.0);
}
