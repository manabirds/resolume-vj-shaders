/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Vertical fluted glass ribs refract underlying iridescent liquid gradients into sharp parallel prismatic beams.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 cosinePalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * 0.2;
  float audioMod = shapeAudio(uAudioMid);

  float ribCoord = uv.x * uRibs;
  float ribFract = fract(ribCoord) - 0.5;
  float ribNormal = -sin(ribFract * 3.14159);

  vec2 refUv = uv + vec2(ribNormal * uRefraction * (1.0 + audioMod), 0.0);
  float pattern = sin(refUv.y * 3.0 + t) + cos(refUv.x * 2.0 - t);

  vec3 col = cosinePalette(
    pattern * uIridescence + t,
    vec3(0.5),
    vec3(0.5),
    vec3(1.0, 1.0, 1.0),
    vec3(0.0, 0.33, 0.67)
  );

  float highlight = pow(abs(ribNormal), 3.0) * (1.2 + audioMod);
  col += vec3(0.8, 0.9, 1.0) * highlight;

  gl_FragColor = vec4(col, 1.0);
}
