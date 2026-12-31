/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bright coherent light beams fan upward from baseline emitter points to create dense volumetric light curtains.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x);
  float lp = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = lp * 6.2831853;
  vec3 col = vec3(0.0);
  float maxEmitters = floor(uEmitterCount * 0.5 + 0.5);
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    if(fi < maxEmitters) {
      vec2 emitter = vec2(0.1 + fi * 0.15, -0.5);
      vec2 d = uv - emitter;
      float th = atan(d.y, d.x);
      float targetTh = 1.0 + sin(t + fi) * 0.3;
      float fan = pow(max(0.0, cos(th - targetTh)), uBeamDensity) * uFanSpread;
      col += vec3(0.1, 0.9, 1.0) * fan;
    }
  }
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  col *= (1.0 + audioBoost * 1.5);
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
