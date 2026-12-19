/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Isometric Acoustic Wave Grid",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float midHit = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  float amp = uAmplitude * (1.0 + midHit * 1.8);

  mat2 rot45 = mat2(0.707106, -0.707106, 0.707106, 0.707106);
  vec2 p = rot45 * uv * uScale;

  float wave = 0.0;
  for (int i = 0; i < 12; i++) {
    float fi = float(i) * 0.5236;
    wave += sin(p.x * 0.6 + p.y * 0.4 + fi + t) * amp;
  }

  vec2 gId = floor(p);
  vec2 gF = fract(p) - 0.5;
  float gridLines = smoothstep(0.04, 0.0, abs(gF.x)) + smoothstep(0.04, 0.0, abs(gF.y));
  float crossDist = min(max(abs(gF.x) - uNodeSize * 2.5, abs(gF.y) - uNodeSize * 0.6),
                        max(abs(gF.y) - uNodeSize * 2.5, abs(gF.x) - uNodeSize * 0.6));
  float crosshair = smoothstep(0.015, 0.0, crossDist);

  float glow = exp(-abs(wave) * 8.0) * 0.9;
  float total = gridLines * 0.25 + crosshair * 1.2 + glow * 0.5;
  total *= smoothstep(1.3, 0.2, length(uv));

  vec3 cBase = mix(vec3(0.0, 0.85, 1.0), vec3(0.7, 0.95, 1.0), crosshair);
  cBase = mix(cBase, vec3(0.9, 0.4, 1.0), hueShift);
  vec3 col = cBase * total;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
