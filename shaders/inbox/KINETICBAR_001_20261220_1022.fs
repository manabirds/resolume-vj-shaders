/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Symmetric kinetic stage bars for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  float flash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  for (int i = 0; i < 12; i++) {
    if (float(i) < uBarCount) {
      float fi = float(i);
      float offset = (fi - uBarCount * 0.5) * 0.08 * uSpread;
      float barY = sin(t + fi * 0.5) * 0.25;
      float barX = 0.2 + offset;
      vec2 bPos = p - vec2(barX, barY);
      float d = length(max(abs(bPos) - vec2(0.015, 0.12), 0.0));
      float glow = 0.001 / (d * d + 0.001);
      vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.6, 0.0), fi / max(1.0, uBarCount - 1.0));
      col += barCol * glow * (1.0 + flash * 2.0);
    }
  }
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
