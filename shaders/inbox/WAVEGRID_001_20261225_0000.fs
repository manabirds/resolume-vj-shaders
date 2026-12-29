/*{ "ISFVSN": "2.0", "CATEGORIES": [ "WAVEGRID" ], "CREDIT": "Expert VJ", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-Degree Isometric Interference Wave Mesh LED Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.3, 8.0) / 8.0 * 6.28318;
  mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 st = rot * uv * uScale;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float wave = sin(st.x + t) * cos(st.y - t) * (uAmplitude + audioMod * 0.1);
  vec2 grid = abs(fract(st + wave) - 0.5);
  float line = min(grid.x, grid.y);
  vec3 col = vec3(0.0, 0.8, 1.0) * (0.02 / (line + 0.005));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
