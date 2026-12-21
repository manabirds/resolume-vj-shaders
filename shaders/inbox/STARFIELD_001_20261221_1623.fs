/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Warp Comet Trails",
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
  vec3 p3  = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.0;
  float speedEff = uSpeed * (1.0 + audioBoost);
  
  if (r > uSpread) {
    for (int j = 0; j < 3; j++) {
      float layer = float(j);
      float sectors = (12.0 + layer * 8.0) * uDensity;
      float sectorId = floor(a / (6.28318 / sectors));
      float randVal = hash12(vec2(sectorId, layer + 1.0));
      
      float t = mod(TIME * speedEff * (0.6 + 0.8 * randVal), 1.0);
      float cometR = uSpread + t * 1.5;
      
      float dist = abs(r - cometR);
      float trail = smoothstep(uTrailLength, 0.0, cometR - r) * step(0.0, cometR - r);
      float bright = exp(-dist * 40.0) * trail;
      
      vec3 color = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), randVal);
      col += color * bright * (0.8 + 0.4 * randVal);
    }
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
