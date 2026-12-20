/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial Astrolabe Compass",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= (1.0 / uScale);
  
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midBoost = pow(clamp(uAudioMid + audioMed * 0.5, 0.0, 1.0), 2.5);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  vec3 gold = vec3(1.0, 0.82, 0.45);
  vec3 cyan = vec3(0.2, 0.9, 1.0);
  vec3 white = vec3(1.0, 1.0, 1.0);
  
  // 1. Concentric circles & Degree ticks
  float rOuter = 0.44;
  float rInner = 0.42;
  float outerRing = smoothstep(0.003, 0.0, abs(r - rOuter)) + smoothstep(0.003, 0.0, abs(r - rInner));
  
  float tickAngle = 6.2831853 / uTicks;
  float tick = abs(mod(theta + 0.5 * tickAngle, tickAngle) - 0.5 * tickAngle) * r;
  float tickMask = step(rInner, r) * step(r, rOuter) * smoothstep(0.002, 0.0, tick);
  col += gold * (outerRing * 0.8 + tickMask * 1.2);
  
  // 2. Constant 4-layer loop counter-rotating tilted elliptical orbital rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rotAngle = t * dir * (0.6 + fi * 0.25) + fi * 0.785398;
    vec2 pRot = rot2D(rotAngle) * uv;
    pRot.y /= max(0.1, 1.0 - uTilt * 0.65);
    float orbitR = 0.18 + fi * 0.07;
    float orbitDist = abs(length(pRot) - orbitR);
    float orbitGlow = 0.002 / (orbitDist + 0.004);
    vec3 layerCol = mix(cyan, gold, fi / 3.0);
    col += layerCol * orbitGlow * (0.8 + midBoost * 1.5);
  }
  
  // 3. Compass 4-way & 8-way star pointer
  vec2 pCompass = rot2D(t * 0.15) * uv;
  float star4 = min(abs(pCompass.x), abs(pCompass.y));
  float starBeam = smoothstep(0.004, 0.0, star4) * smoothstep(0.42, 0.0, r);
  vec2 p45 = rot2D(0.785398) * pCompass;
  float star8 = min(abs(p45.x), abs(p45.y));
  float starBeam8 = smoothstep(0.003, 0.0, star8) * smoothstep(0.28, 0.0, r);
  col += white * (starBeam * 0.9 + starBeam8 * 0.5);
  
  // Black floor clipping to maintain pure pitch black
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
