/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D Standing Wave Resonance Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / max(uScale, 0.01);
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float subKick = shapeAudio(uAudioSub);
  
  float aCoeff = cos(tLoop) + subKick * 0.5;
  float bCoeff = sin(tLoop);
  
  float n = floor(uModeN + 0.5);
  float m = floor(uModeM + 0.5);
  float pi = 3.14159265;
  
  float f = aCoeff * sin(n * pi * p.x) * sin(m * pi * p.y) + bCoeff * sin(m * pi * p.x) * sin(n * pi * p.y);
  
  // Analytical gradient for uniform line thickness
  float dfdx = aCoeff * n * pi * cos(n * pi * p.x) * sin(m * pi * p.y) + bCoeff * m * pi * cos(m * pi * p.x) * sin(n * pi * p.y);
  float dfdy = aCoeff * m * pi * sin(n * pi * p.x) * cos(m * pi * p.y) + bCoeff * n * pi * sin(m * pi * p.x) * cos(n * pi * p.y);
  float gradLen = max(length(vec2(dfdx, dfdy)), 1e-4);
  
  float distToNodal = abs(f) / gradLen;
  float halfW = uLineWidth * 0.5;
  float edgeAa = max(fwidth(distToNodal), 1e-4);
  float lineCore = smoothstep(halfW + edgeAa, halfW - edgeAa, distToNodal);
  float glow = 0.006 / (distToNodal + 0.008);
  
  // Cosine palette for subtle resonance hue
  vec3 col = (0.5 + 0.5 * cos(vec3(0.1, 0.45, 0.8) * 6.28318 + distToNodal * 2.0 + tLoop)) * (lineCore + glow);
  col += vec3(0.3, 0.6, 1.0) * glow * (1.0 + subKick * 1.5);
  
  // Center / border negative space mask
  col *= smoothstep(0.9, 0.75, length(uv));
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
