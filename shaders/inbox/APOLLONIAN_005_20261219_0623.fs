/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Apollonian Gasket Fractal Rings for Layer 3 Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.4 + (audioBass * 0.3);
  
  vec2 p = uv * (uScale + audioKick * 0.2);
  float s = 1.0;
  float minD = 1000.0;
  
  // Apollonian constant-bound iterative inversion
  for (int i = 0; i < 8; i++) {
    // Box fold modulated by offset
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.25;
    
    // Circle inversion
    float r2 = max(dot(p, p), 0.0001);
    float k = (1.15 + sin(t) * 0.1) / r2;
    p *= k;
    s *= k;
    
    // Track tangent rings distance field
    minD = min(minD, abs(length(p) - 0.8) / s);
  }
  
  float ringGlow = uGlow / (minD + 0.0015);
  vec3 c1 = vec3(0.0, 0.9, 1.0);
  vec3 c2 = vec3(1.0, 0.8, 0.2);
  vec3 c3 = vec3(1.0, 1.0, 1.0);
  
  vec3 col = mix(c1, c2, sin(length(uv) * 4.0 - t) * 0.5 + 0.5);
  col = mix(col, c3, clamp(ringGlow * 0.25, 0.0, 1.0)) * ringGlow;
  
  // Pure black negative space
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
