/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical concert lighting fixtures tilt and extend in balanced symmetry, projecting bright emissive beams into the scene.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = vec2(abs(uv.x), uv.y);
  float t = TIME * uSpeed;
  float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * uStrobe;
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    if (float(i) >= uBarCount) continue;
    float fi = float(i);
    float xPos = (fi + 0.5) * (uSpread / uBarCount);
    
    float barDist = abs(p.x - xPos);
    float yOffset = sin(t + fi * 0.5) * 0.3;
    float barLen = 0.4 + 0.2 * cos(t * 1.5 + fi);
    
    if (barDist < 0.02 && abs(p.y - yOffset) < barLen) {
      col += vec3(1.0, 0.9, 0.8) * (1.0 + audioFlash);
      col += vec3(0.0, 0.6, 1.0) * (0.02 / (barDist + 0.001));
    }
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
