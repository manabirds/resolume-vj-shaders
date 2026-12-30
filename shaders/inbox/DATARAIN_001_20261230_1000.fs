/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp rectangular parity-bar clusters step down sparse vertical telemetry lanes, flipping bit states cleanly across wide pitch-black canyons without texture lookups.",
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
  return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float audioKick = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float colId = floor(uv.x * uColumns);
  float colRand = hash11(colId + 19.34);
  
  vec3 col = vec3(0.0);
  
  if (colRand < uDensity) {
    float dropSpeed = (0.6 + 0.8 * hash11(colId * 3.17)) * uSpeed;
    float t = TIME * dropSpeed + colRand * 10.0;
    float yProg = fract(-uv.y * 1.5 + t);
    
    float subBlock = floor(uv.y * 64.0);
    float bitActive = step(0.35, hash21(vec2(colId, subBlock + floor(t * 8.0))));
    
    float head = 1.0 - smoothstep(0.0, 0.04, yProg);
    float tail = exp(-yProg / max(uTailLength, 0.05)) * step(0.0, yProg);
    
    float xFrac = fract(uv.x * uColumns);
    float barMask = smoothstep(0.12, 0.22, xFrac) * (1.0 - smoothstep(0.78, 0.88, xFrac));
    
    vec3 cHead = vec3(0.9, 1.0, 1.0) * head * (1.5 + audioKick * 3.0);
    vec3 cTail = mix(vec3(0.0, 1.0, 0.6), vec3(0.0, 0.7, 1.0), hash11(colId)) * tail * bitActive;
    
    col = (cHead + cTail) * barMask;
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
