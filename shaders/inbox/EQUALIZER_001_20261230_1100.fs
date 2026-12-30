/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-crisp mirror-symmetric stacks of wafer-thin LED spectrum bars surge up and down from an ultra-dark horizon datum, launching suspended peak-hold needles that linger briefly before dropping cleanly.",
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
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  
  float aL = shapeAudio(uAudioLow);
  float aM = shapeAudio(uAudioMid);
  float aH = shapeAudio(uAudioHigh);
  
  vec2 p = vec2(abs(uv.x), abs(uv.y));
  float colIndex = floor(p.x * uBarCount);
  float normX = colIndex / uBarCount;
  
  float freqWave = sin(normX * 9.42 + t) * 0.2 + cos(normX * 18.84 - t * 1.5) * 0.1;
  float audioWeight = mix(aL, mix(aM, aH, smoothstep(0.4, 0.8, normX)), smoothstep(0.0, 0.4, normX));
  float height = clamp(0.1 + freqWave * 0.4 + audioWeight * 0.55, 0.05, 0.48);
  
  float barCellX = fract(p.x * uBarCount);
  float barMaskX = smoothstep(0.12, 0.15, barCellX) * smoothstep(0.88, 0.85, barCellX);
  
  float segCellY = fract(p.y * uSegments);
  float segIndex = floor(p.y * uSegments);
  float segMaskY = smoothstep(0.15, 0.2, segCellY) * smoothstep(0.85, 0.8, segCellY);
  
  float activeCell = step(p.y, height) * step(segIndex, height * uSegments);
  float peakY = height + 0.02 + sin(t * 3.0 + normX * 6.0) * 0.015;
  float isPeak = step(abs(p.y - peakY), 0.005) * step(p.x, uBarCount / uBarCount);
  
  vec3 barCol = mix(vec3(0.0, 0.85, 1.0), vec3(0.1, 0.25, 0.95), normX);
  if (segIndex > uSegments * 0.3) barCol = mix(barCol, vec3(1.0), 0.7);
  
  vec3 col = barCol * activeCell * barMaskX * segMaskY * 1.6;
  col += vec3(1.0, 0.15, 0.6) * isPeak * barMaskX * 2.2;
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
