/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Volumetric Laser Scan Beam Visual",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * tau;
  
  vec3 finalCol = vec3(0.0);
  for(float i = 0.0; i < 16.0; i += 1.0) {
    if(i >= uBeamCount) break;
    float angle = sin(t + i * uSpread) * 1.2;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 rotUV = rot * uv;
    
    float beam = exp(-abs(rotUV.x) * uSharpness);
    vec3 beamCol = vec3(0.1, 0.8, 1.0);
    if(mod(i, 2.0) > 0.5) beamCol = vec3(1.0, 0.1, 0.5);
    
    finalCol += beamCol * beam * (0.6 + pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.8);
  }
  
  // ACES Filmic Tonemapping
  finalCol = (finalCol * (2.51 * finalCol + 0.03)) / (finalCol * (2.43 * finalCol + 0.59) + 0.14);
  float luma = max(finalCol.r, max(finalCol.g, finalCol.b));
  finalCol *= smoothstep(0.01, 0.05, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(finalCol, alpha);
}
