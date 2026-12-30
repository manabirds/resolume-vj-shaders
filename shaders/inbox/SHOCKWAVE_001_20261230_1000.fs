/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric pressure shockwaves detonate outward across stark blackness, splitting into spiked chromatic dispersion fronts as each expanding ring decelerates.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 311.7) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float jagged = sin(phi * 18.0 + tLoop) * cos(phi * 7.0 - tLoop * 2.0) * uJaggedness;
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uWaves) break;
    float fi = float(i);
    float phase = fract(tLoop * 0.35 + fi * 0.28);
    float blastRad = sqrt(phase) * 0.85 * (1.0 + kick * 0.4);
    float fade = (1.0 - phase) * step(0.02, phase);
    
    float dR = abs(r - (blastRad + jagged - uDispersion));
    float dG = abs(r - (blastRad + jagged));
    float dB = abs(r - (blastRad + jagged + uDispersion));
    
    float wR = exp(-dR * 40.0) * fade;
    float wG = exp(-dG * 55.0) * fade;
    float wB = exp(-dB * 40.0) * fade;
    
    accumCol += vec3(wR * 1.2, wG * 1.5, wB * 1.8);
  }
  
  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
