/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Tilted celestial bezel rings engraved with anti-aliased Vernier ticks precess around an immaculate dark center aperture, flashing sharp orbital pulses where rotating azimuth markers cross.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bassPulse = pow(clamp(audioBass * uAudioReact, 0.0, 1.0), 2.5);
  
  // Pseudo-3D Euler gimbal tilt
  vec2 p = uv;
  p.y /= 0.78 + 0.08 * cos(t * 0.5);
  p = rot2D(0.2 * sin(t * 0.3)) * p;
  
  float r = length(p);
  float ang = atan(p.y, p.x);
  
  // Strict center logo sanctuary gap
  float centerMask = smoothstep(uCenterGap, uCenterGap + 0.02, r);
  
  vec3 col = vec3(0.0);
  
  // Nested concentric gimbal rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ringR = uCenterGap + 0.07 + fi * 0.11;
    float dRing = abs(r - ringR);
    float ringLine = smoothstep(3.0 * fwidth(dRing), 0.0, dRing);
    
    // Rotating Vernier tick marks
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rotAng = ang + dir * t * (0.4 + 0.15 * fi);
    float ticksCount = 48.0 + fi * 24.0;
    float tickWave = cos(rotAng * ticksCount);
    float tickLine = smoothstep(0.85, 0.98, tickWave) * smoothstep(0.02, 0.0, dRing);
    
    // Orbital travelling pulses
    float pulseHead = fract(rotAng / 6.2831853);
    float pulseGlow = exp(-abs(pulseHead - 0.5) * 12.0) * (1.0 + 2.0 * bassPulse);
    
    vec3 ringColor = mix(vec3(0.2, 0.7, 1.0), vec3(0.9, 0.95, 1.0), fi * 0.25);
    col += (ringLine * 0.8 + tickLine * 1.5 + ringLine * pulseGlow * uGlow) * ringColor;
  }
  
  // Azimuth pointer cross-needle
  vec2 pRot = rot2D(t * 0.7) * p;
  float needle = smoothstep(2.5 * fwidth(pRot.y), 0.0, abs(pRot.y)) * smoothstep(uCenterGap + 0.02, 0.88, abs(pRot.x));
  col += needle * vec3(0.0, 1.0, 0.8) * 1.3;
  
  col *= centerMask * uExposure;
  
  // Tonemap & Black-floor cut for Layer 3 Add/Screen blend
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
