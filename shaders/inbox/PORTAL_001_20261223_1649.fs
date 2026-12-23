/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite Mirror Polygonal Neon Portal Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdRegularPolygon(vec2 p, float r, float n) {
  float angle = 3.14159265 / n;
  float a = mod(atan(p.y, p.x) + angle, 2.0 * angle) - angle;
  return length(p) * cos(a) - r * cos(angle);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float lowPulse = shapeAudio(uAudioLow);
  
  vec3 col = vec3(0.0);
  const int NUM_FRAMES = 12;
  
  for (int i = 0; i < NUM_FRAMES; i++) {
    float fi = float(i);
    float pProgress = fract(fi / float(NUM_FRAMES) - (TIME * uSpeed * 0.25));
    float scale = exp((pProgress - 1.0) * 3.8) * (1.0 + lowPulse * 0.25);
    
    float rotAngle = (1.0 - pProgress) * uTwist * 4.0 + tLoop;
    mat2 rotM = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
    vec2 pRot = rotM * uv;
    
    float polyDist = sdRegularPolygon(pRot, scale * 0.75, uSides);
    float dAa = abs(polyDist) / max(fwidth(polyDist), 1e-4);
    float lineCore = smoothstep(1.5, 0.0, dAa);
    float glow = (uFrameWidth * 0.5) / (abs(polyDist) + 0.008);
    
    vec3 frameColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.85, 0.3, 1.0), pProgress);
    col += (lineCore * 1.5 + glow) * frameColor * pProgress;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
