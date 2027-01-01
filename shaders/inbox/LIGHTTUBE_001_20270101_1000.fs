/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical rows of slender architectural LED light tubes stand back in perspective flanking a clean pitch-black center logo bay, pulsing with brisk vertical chase packets and crisp diffuser core glow.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.5;
  
  float symX = abs(uv.x);
  float centerMask = smoothstep(uCenterGap, uCenterGap + 0.05, symX);
  
  float count = floor(uTubeCount + 0.5);
  float colWidth = 1.0 / count;
  float tubeId = floor((symX - uCenterGap) / colWidth);
  float tubeLocalX = mod(symX - uCenterGap, colWidth) - colWidth * 0.5;
  
  float tubeCore = abs(tubeLocalX) / max(fwidth(tubeLocalX), 1e-4);
  float tubeGlow = 0.003 / (abs(tubeLocalX) + 0.004);
  
  float dirSign = sign(uDirection + 0.001);
  float yPhase = uv.y * dirSign + t * 2.0 + tubeId * 0.45;
  float segment = smoothstep(1.0 - uSegLen, 1.0, sin(yPhase * 4.0) * 0.5 + 0.5);
  
  vec3 tubeColor = mix(vec3(0.2, 0.7, 1.0), vec3(0.8, 0.95, 1.0), segment);
  tubeColor = mix(tubeColor, vec3(0.5, 0.1, 0.9), clamp(tubeId * 0.08, 0.0, 1.0));
  
  float lit = (tubeGlow + segment * 1.8) * uGlow * (1.0 + kick);
  vec3 col = tubeColor * lit * centerMask;
  
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  float alphaCut = smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col * alphaCut, alpha * alphaCut);
}
