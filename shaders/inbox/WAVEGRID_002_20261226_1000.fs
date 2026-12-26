/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A forty-five-degree isometric wireframe membrane flexes under dual interfering acoustic wave emitters, illuminating glowing diagonal crests suspended cleanly inside open black space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 }, { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 p = rot * uv * uScale;
  float ampMod = uAmplitude + pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.2;
  float wave = sin(p.x + t) * cos(p.y - t) * ampMod;
  vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
  float line = min(grid.x, grid.y);
  float node = 1.0 - smoothstep(0.0, uNodeSize * uScale, line);
  vec3 col = vec3(0.0, 0.8, 1.0) * (1.0 - min(line, 1.0)) * 0.7;
  col += vec3(1.0, 1.0, 1.0) * node * 1.5;
  col += vec3(0.1, 0.5, 0.9) * abs(wave) * 3.0;
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
