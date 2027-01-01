/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A steeply foreshortened celestial compass rose hovers low in pitch-black space beneath tilted eccentric orbital tracks, sweeping crisp cardinal star-needles and orbiting node pips with damped magnetic settling.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot2D(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  // Concentric compass rose dial
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float ring1 = abs(r - 0.38) - 0.002;
  float ring2 = abs(r - 0.42) - 0.0015;
  float ringAA = (0.002 / (abs(ring1) + 0.0015) + 0.0015 / (abs(ring2) + 0.001));
  col += vec3(0.4, 0.8, 1.0) * ringAA * 0.4;
  
  // Degree ticks
  float tickA = abs(sin(theta * (uTicks * 0.5)));
  float tickMask = smoothstep(0.38, 0.42, r) * smoothstep(0.425, 0.42, r);
  col += vec3(0.9, 0.95, 1.0) * pow(tickA, 18.0) * tickMask * 1.5;
  
  // Cardinal star spires
  vec2 starP = abs(uv * rot2D(t * 0.2));
  float spire = min(starP.x + starP.y * 5.0, starP.y + starP.x * 5.0);
  float star = smoothstep(0.015, 0.001, spire) * smoothstep(0.35, 0.0, r);
  col += vec3(1.0, 0.85, 0.4) * star * 1.6;
  
  // 4 Tilted elliptical orbital rings with orbiting planetoids
  const int ORBITS = 4;
  for (int i = 0; i < ORBITS; i++) {
    float fi = float(i);
    float orbitRot = t * (mod(fi, 2.0) == 0.0 ? 1.0 : -0.7) + fi * 0.7854;
    vec2 oUv = uv * rot2D(orbitRot);
    oUv.y /= max(1.0 - uTilt * 0.6, 0.1);
    
    float oRadius = 0.22 + fi * 0.065;
    float oDist = abs(length(oUv) - oRadius);
    col += vec3(0.2, 0.6, 1.0) * (0.0015 / (oDist + 0.002)) * (1.0 + midAudio * 1.8);
    
    // Planetoid node dot
    float pAngle = t * 1.5 * (fi + 1.0);
    vec2 planetP = vec2(cos(pAngle), sin(pAngle)) * oRadius;
    float pDist = length(oUv - planetP);
    col += vec3(1.0, 1.0, 1.0) * exp(-pDist * 60.0) * 2.0;
  }
  
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  float alphaCut = smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col * alphaCut, alpha * alphaCut);
}
