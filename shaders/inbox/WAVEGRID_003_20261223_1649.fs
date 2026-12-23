/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic wave mesh with dual ribbon interference.",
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
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float midReact = shapeAudio(uAudioMid) * 1.7;
  float totalAmp = uAmplitude * (1.0 + midReact);

  mat2 rot = mat2(0.70710678, -0.70710678, 0.70710678, 0.70710678);
  vec2 p = rot * uv * uScale;

  float waveA = 0.0;
  float waveB = 0.0;
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float pOffset = fi * 0.52359877 + loopT;
    waveA += sin(p.x * (0.9 + fi * 0.28) + pOffset);
    waveB += cos(p.y * (0.8 + fi * 0.32) - pOffset);
  }
  waveA = (waveA / 12.0) * totalAmp;
  waveB = (waveB / 12.0) * totalAmp;

  vec2 gridP = fract(p + vec2(waveA, waveB)) - 0.5;
  float gridLine = min(abs(gridP.x), abs(gridP.y));
  float lineVal = exp(-abs(gridLine) / max(fwidth(gridLine) * 1.2, 1e-4));

  float crossDist = length(gridP);
  float crossVal = smoothstep(uNodeSize, uNodeSize * 0.3, crossDist);

  vec3 colMesh = mix(vec3(0.0, 0.65, 1.0), vec3(0.8, 0.95, 1.0), clamp((waveA + waveB) * 3.5 + 0.5, 0.0, 1.0));
  vec3 col = colMesh * lineVal * 1.35;
  col += vec3(1.0, 1.0, 1.0) * crossVal * (1.5 + midReact * 1.5);

  col *= smoothstep(1.35, 0.35, length(uv));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
