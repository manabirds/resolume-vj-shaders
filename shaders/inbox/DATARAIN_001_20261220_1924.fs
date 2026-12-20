/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural Digital Data Rain Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) { return fract(sin(p * 127.1) * 43758.5453123); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  
  float colIndex = floor((uv.x + 0.8) * (uColumns * 0.625));
  float rndSeed = hash11(colIndex + 11.23);
  
  if (rndSeed > uDensity) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float colSpeed = 0.5 + 0.8 * hash11(colIndex * 31.41);
  float streamY = fract(uv.y * 0.5 + loopProg * colSpeed + hash11(colIndex * 7.7));
  
  float pixelCell = fract(uv.y * 55.0);
  float pixelBlock = step(0.2, pixelCell);
  
  float head = smoothstep(0.0, 0.03, streamY) * smoothstep(0.06, 0.03, streamY);
  float tail = exp(-streamY * (1.0 / max(uTailLength, 0.05)) * 4.0) * step(0.03, streamY);
  
  float highPulse = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5) * 2.0;
  
  vec3 tailCol = 0.5 + 0.5 * cos(vec3(0.3, 0.6, 0.1) * 6.28318 + hueShift * 6.28318);
  vec3 headCol = vec3(0.9, 1.0, 1.0);
  
  vec3 col = (tailCol * tail + headCol * head * (1.8 + highPulse)) * pixelBlock;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
