/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Comet Trails Warp Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Center safe zone mask
  float safeZone = smoothstep(uSpread, uSpread + 0.1, r);
  
  float t = TIME * uSpeed * (1.0 + pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.6);
  vec3 finalCol = vec3(0.0);
  
  for (int layer = 0; layer < 4; layer++) {
    float lScale = float(layer + 1) * 8.0 * uDensity;
    float cellId = floor(a * lScale / 6.2831853);
    float rnd = hash12(vec2(cellId, float(layer)));
    
    float speed = 0.5 + rnd * 0.8;
    float z = mod(t * speed + rnd, 1.0);
    float trailR = z * 1.2;
    
    float dist = abs(r - trailR);
    float trail = smoothstep(uTrailLength * z, 0.0, trailR - r) * step(0.0, trailR - r);
    float glow = (0.003 / max(dist, 0.001)) * trail;
    
    vec3 c = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.2, 1.0), rnd);
    finalCol += c * glow * safeZone;
  }
  
  float luma = max(finalCol.r, max(finalCol.g, finalCol.b));
  finalCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(finalCol, alpha);
}
