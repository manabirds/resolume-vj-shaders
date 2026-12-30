/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parallel taut light strings vibrate in crisp standing-wave harmonics separated by wide dark bands, resonating independently across low, mid, and high spectral lanes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 accumCol = vec3(0.0);
  float span = 0.85;
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uStrings) break;
    float fi = float(i);
    float yBase = mix(-span * 0.5, span * 0.5, fi / max(uStrings - 1.0, 1.0));
    
    float bandReact = (fi < 3.0) ? bass : (fi < 7.0 ? mid : high);
    float mode = floor(fi * 0.5 + 1.0) * uHarmonics * 0.5;
    
    float xNorm = uv.x + 0.5;
    float standing = sin(3.14159265 * mode * xNorm) * sin(tLoop * (mode + 1.0));
    float waveY = yBase + standing * uAmplitude * (1.0 + bandReact * 2.2);
    
    float d = abs(uv.y - waveY);
    float core = 1.0 - smoothstep(0.001, 0.006, d);
    float glow = exp(-d * 60.0);
    
    vec3 sCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.2, 1.0), fi / max(uStrings, 1.0));
    accumCol += (sCol * core * 2.0 + sCol * glow * 0.9) * (0.4 + bandReact * 1.5);
  }
  
  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
