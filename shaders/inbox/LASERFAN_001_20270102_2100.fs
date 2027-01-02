/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric laser beams fan upward from baseline emitters, cutting volumetric light arcs through the dark.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y += 0.5;
  
  float t = TIME * uSpeed * 0.4;
  vec3 col = vec3(0.0);
  float audioFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    if (fi * 2.0 >= uEmitterCount) break;
    
    float xOffset = (fi + 0.5) * 0.25;
    vec2 pLeft = uv - vec2(-xOffset, 0.0);
    vec2 pRight = uv - vec2(xOffset, 0.0);
    
    float aLeft = atan(pLeft.x, pLeft.y);
    float rLeft = length(pLeft);
    float aRight = atan(pRight.x, pRight.y);
    float rRight = length(pRight);
    
    float sweepLeft = sin(aLeft * uBeamDensity + t + fi) * 0.5 + 0.5;
    float sweepRight = sin(aRight * uBeamDensity - t - fi) * 0.5 + 0.5;
    
    float beamL = pow(sweepLeft, 8.0) / max(rLeft, 0.1);
    float beamR = pow(sweepRight, 8.0) / max(rRight, 0.1);
    
    float spreadMask = exp(-abs(aLeft) * (2.0 / uFanSpread));
    float spreadMaskR = exp(-abs(aRight) * (2.0 / uFanSpread));
    
    col += vec3(0.0, 1.0, 0.9) * beamL * spreadMask;
    col += vec3(0.8, 0.2, 1.0) * beamR * spreadMaskR;
  }
  
  col *= (1.0 + audioFlash * 3.0);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
