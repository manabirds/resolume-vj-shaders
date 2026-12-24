/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric dual-wing LED spectrum equalizer with peak meters.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float x = abs(uv.x);
  float y = uv.y + 0.38;
  
  float loop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(max(uAudioLow, audioBass));
  float mid = shapeAudio(max(uAudioMid, audioMed));
  float high = shapeAudio(max(uAudioHigh, audioHigh));
  
  float colIdx = floor(x * uBarCount);
  float normCol = colIdx / uBarCount;
  
  vec3 col = vec3(0.0);
  if (normCol < 0.95 && y > 0.0 && y < 0.8) {
    float localX = fract(x * uBarCount);
    float segIdx = floor(y * uSegments);
    float localY = fract(y * uSegments);
    
    float bandLevel = mix(bass, mid, smoothstep(0.0, 0.45, normCol));
    bandLevel = mix(bandLevel, high, smoothstep(0.45, 0.9, normCol));
    
    float wave = sin(normCol * 12.0 - loop * 2.0) * 0.15 + 0.25;
    float targetH = clamp(wave + bandLevel * 0.55, 0.05, 0.78);
    float currentH = segIdx / uSegments;
    
    float cellMask = step(0.18, localX) * step(localX, 0.82) * step(0.2, localY) * step(localY, 0.8);
    
    if (currentH <= targetH) {
      vec3 baseCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.2, 0.3, 1.0), currentH / 0.8);
      col = baseCol * cellMask * 1.5;
    }
    
    float peakH = floor(targetH * uSegments) / uSegments;
    if (abs(currentH - peakH) < (1.0 / uSegments)) {
      col = mix(col, vec3(1.0, 0.2, 0.8) * 1.8 * cellMask, 0.85);
    }
  }
  
  col *= smoothstep(1.15, 0.75, x);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
