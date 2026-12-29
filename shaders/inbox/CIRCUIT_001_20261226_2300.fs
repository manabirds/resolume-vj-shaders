/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Right-angle copper traces form intricate circuit paths where luminous data packets race along interconnected nodes. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 grid = abs(fract(uv * uScale - 0.5) - 0.5);
  float line = min(grid.x, grid.y);
  float t = mod(TIME * uSpeed, 8.0);
  float pulse = sin(uv.x * 10.0 + t * uPacketRate * 6.283);
  float trace = smoothstep(0.05, 0.0, line);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0, 1.0, 0.5) * trace * (0.5 + 0.5 * pulse) * (1.0 + audioBoost * 2.0) * uGlow;
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
