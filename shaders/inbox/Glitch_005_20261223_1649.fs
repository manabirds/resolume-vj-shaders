/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Dynamic RGB chromatic split waves and neon cyber data-streams.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float slice = floor(uv.y * uDensity + t * 5.0);
  float glitchOffset = sin(slice * 43.12 + t) * uGlitchIntensity * 0.05 * (1.0 + audioBoost);
  vec2 uvR = uv + vec2(glitchOffset * 1.2, 0.0);
  vec2 uvG = uv + vec2(glitchOffset * 0.4, 0.0);
  vec2 uvB = uv - vec2(glitchOffset * 0.8, 0.0);
  float patR = step(0.5, sin(uvR.x * 20.0 + t * 4.0));
  float patG = step(0.5, cos(uvG.y * 20.0 - t * 3.0));
  float patB = step(0.5, sin((uvB.x + uvB.y) * 15.0 + t));
  vec3 col = vec3(patR, patG, patB);
  col += vec3(0.0, 0.5, 1.0) * (1.0 - abs(uv.y));
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
