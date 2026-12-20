/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic Standing Wave Strings Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  float xNorm = clamp(uv.x + 0.8, 0.0, 1.6) / 1.6;
  float fixedEndEnvelope = sin(xNorm * 3.14159265);
  
  vec3 col = vec3(0.0);
  float bLow = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  float bMid = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  float bHigh = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uStrings) break;
    float fi = float(i);
    float yBase = (fi / (uStrings - 1.0) - 0.5) * 0.9;
    
    float bandBoost = (fi < 4.0) ? bLow : ((fi < 9.0) ? bMid : bHigh);
    float mode = 1.0 + mod(fi, uHarmonics);
    float wave = sin(3.14159265 * mode * xNorm) * sin(t * (1.0 + fi * 0.15));
    float yPos = yBase + wave * (uAmplitude + bandBoost * 0.08) * fixedEndEnvelope;
    
    float d = abs(uv.y - yPos);
    float filament = exp(-d * 180.0) + exp(-d * 22.0) * 0.3;
    
    vec3 strCol = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.28318 + fi * 0.35 + hueShift * 6.28318);
    strCol = mix(strCol, vec3(1.0), exp(-d * 240.0));
    col += strCol * filament * (0.8 + bandBoost * 1.2);
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
