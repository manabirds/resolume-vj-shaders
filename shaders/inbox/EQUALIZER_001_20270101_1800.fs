/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrically mirrored audio frequency spectrum bars rise and fall with crisp peak indicators across the lower display boundaries.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.78539816;
  
  vec2 p = vec2(abs(uv.x), uv.y);
  float bass = shapeAudio(uAudioLow);
  float mid = shapeAudio(uAudioMid);
  float high = shapeAudio(uAudioHigh);
  
  float barId = floor(p.x * uBarCount);
  float barHeight = 0.3 + 0.3 * sin(barId * 0.5 + t) + (barId < uBarCount * 0.3 ? bass : (barId < uBarCount * 0.7 ? mid : high)) * 0.5;
  
  vec2 cell = fract(vec2(p.x * uBarCount, (p.y + 0.5) * uSegments));
  float inBar = step(p.x, 0.45) * step(p.y, barHeight - 0.5) * step(0.15, cell.x) * step(cell.x, 0.85) * step(0.15, cell.y);
  
  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.8), p.y + 0.5);
  col += vec3(1.0) * step(barHeight - 0.1, p.y + 0.5);
  col *= inBar;
  
  col *= smoothstep(0.5, 0.2, p.x);
  col = acesApprox(col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
