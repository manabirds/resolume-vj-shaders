/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Procedural digital data rain [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatFlash = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float colIndex = floor((uv.x + 1.0) * 0.5 * uColumns);
  float colRand = hash11(colIndex + 17.13);
  
  vec3 col = vec3(0.0);
  if (colRand < uDensity) {
    float spd = mix(0.6, 1.6, hash11(colIndex * 3.71)) * uSpeed;
    float t = TIME * spd + colRand * 100.0;
    float y = uv.y + 0.5;
    float streamY = fract(y - t * 0.25);
    
    float row = floor((y - t * 0.25) * 40.0);
    float glyphFlicker = step(0.18, hash21(vec2(colIndex, row + floor(t * 2.0))));
    
    float head = smoothstep(0.02, 0.0, streamY);
    float tail = exp(-streamY / max(uTailLength, 0.05)) * step(streamY, uTailLength * 1.5);
    
    vec3 headCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0), head * 0.85);
    vec3 tailCol = mix(vec3(0.0, 0.4, 0.3), vec3(0.0, 0.85, 0.55), streamY / uTailLength);
    
    float intensity = (head * 2.5 + tail * 1.2) * glyphFlicker;
    intensity *= (1.0 + beatFlash * 2.0);
    col = mix(tailCol, headCol, head) * intensity;
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
