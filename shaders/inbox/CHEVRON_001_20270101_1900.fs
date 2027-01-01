/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Stacked angular neon arrows sweep inward from both lateral margins, dissolving into sharp electrical sparks precisely before entering the pitch-black center logo sanctuary.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "uSlope", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5},
    {"NAME": "uSpacing", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8},
    {"NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.78539816 * uDirection;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = vec2(abs(uv.x), uv.y);
  float centerMask = smoothstep(uCenterGap * 0.5, uCenterGap * 0.9, p.x);
  
  float d = abs(p.y - abs(p.x) * uSlope - t);
  float linePattern = smoothstep(0.02 + kick * 0.02, 0.0, mod(d, uSpacing) - 0.01);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * linePattern * uGlow * centerMask;
  col += vec3(0.8, 0.1, 0.9) * linePattern * 0.5 * centerMask;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
