/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous symmetrical Gielis Superformula geometric emblem.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;
  float lowKick = shapeAudio(uAudioLow) * 0.6 + beatPulse;
  float midReact = shapeAudio(uAudioMid) * 0.8;
  float highReact = shapeAudio(uAudioHigh) * 0.5;

  float r = length(uv) * uScale * (1.0 - lowKick * 0.2);
  float theta = atan(uv.y, uv.x) + loopT * 0.5;

  float m = floor(uLobes + 0.5) * 0.25;
  float n1 = 1.0 + uMorph + sin(loopT) * 0.5;
  float n2 = 1.5 + midReact;
  float n3 = 1.5 + highReact;
  float t1 = abs(cos(m * theta));
  float t2 = abs(sin(m * theta));
  float rSuper = pow(pow(t1, n2) + pow(t2, n3), -1.0 / max(n1, 0.05));

  float shapeDist = abs(r - rSuper);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 12; i++) {
    if (float(i) >= uLobes + 4.0) continue;
    float fi = float(i);
    float contourR = rSuper * (0.3 + fi * (0.8 / max(uLayers, 1.0)));
    float d = abs(r - contourR);
    float lineAA = d / max(fwidth(d), 1e-4);
    float ring = exp(-lineAA * 1.5) * (1.0 + lowKick);

    vec3 pal = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + fi * 0.15 + loopT * 0.1));
    col += pal * ring * (uGlow * 0.8);
  }

  float mainAA = shapeDist / max(fwidth(shapeDist), 1e-4);
  col += vec3(0.8, 0.95, 1.0) * exp(-mainAA * 1.0) * 1.8;
  col *= smoothstep(1.2, 0.2, length(uv));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
