/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Floating optical thin-film interference ribbons evaluate RGB path differences to reveal shifting iridescent color bands.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * 0.5;
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  
  vec3 col = vec3(0.0);
  
  // Floating optical ribbon sine curves
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float waveY = 0.3 * sin(uv.x * (2.0 + fi) + t + fi * 1.5);
    float d = abs(uv.y - waveY);
    float ribbon = smoothstep(0.08 + bass * 0.05, 0.005, d);
    
    float pathDiff = uFilmThickness * (1.0 + waveY + sin(t + fi));
    vec3 iridescence = thinFilmSpectrum(pathDiff);
    
    col += iridescence * ribbon * uGlow;
  }
  
  col *= smoothstep(0.8, 0.3, abs(uv.x));
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
