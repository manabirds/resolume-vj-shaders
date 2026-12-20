/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric Acoustic Wave Mesh [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398163;
  float beatBoost = shapeAudio(uAudioMid) * 0.25;
  float amp = uAmplitude * (1.0 + beatBoost * 1.5);

  mat2 rot45 = mat2(0.707106, -0.707106, 0.707106, 0.707106);
  vec2 iso = rot45 * uv * uScale;

  vec3 col = vec3(0.0);
  const int NUM_RIBBONS = 12;
  for (int i = 0; i < NUM_RIBBONS; ++i) {
    float fi = float(i);
    float offset = fi * 0.52359877;
    float wave = sin(iso.x * 0.8 + t + offset) * amp + cos(iso.y * 0.6 - t * 0.7 + offset * 1.3) * amp * 0.5;
    float lineD = abs(iso.y - (fi - 5.5) * 1.4 - wave);
    float fw = max(fwidth(lineD), 0.001);
    float alphaLine = smoothstep(fw * 1.8, 0.0, lineD);
    vec3 ribbonCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.9, 1.0), float(i % 2));
    col += ribbonCol * alphaLine * 0.8;
  }

  vec2 gridFract = abs(fract(iso + 0.5) - 0.5);
  float crossDist = min(max(gridFract.x - uNodeSize, gridFract.y - uNodeSize * 0.2), max(gridFract.y - uNodeSize, gridFract.x - uNodeSize * 0.2));
  float crossAlpha = smoothstep(0.015, 0.0, crossDist) * (1.0 + beatBoost * 2.0);
  col += vec3(0.95, 1.0, 1.0) * crossAlpha;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alphaOut = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alphaOut);
}
