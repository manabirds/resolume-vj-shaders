/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-velocity stellar fragments streak outward from a dark focal abyss, stretching into vibrant emissive light tails.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float speedMod = uSpeed * (1.0 + audioKick * 2.0);
  
  if (r > uSpread) {
    for (int i = 0; i < 4; i++) {
      float id = float(i) + 1.0;
      float starA = fract(sin(id * 12.9898) * 43758.5453) * 6.283;
      float starR = mod(r - TIME * speedMod * (0.5 + id * 0.3), 2.0);
      float distToTrail = abs(a - starA);
      
      if (distToTrail < 0.1 / starR) {
        float intensity = smoothstep(2.0, 0.0, starR) * uDensity;
        col += vec3(0.2, 0.7, 1.0) * intensity * (1.0 - distToTrail * 10.0);
      }
    }
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
