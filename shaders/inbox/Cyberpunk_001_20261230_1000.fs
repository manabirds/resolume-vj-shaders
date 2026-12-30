/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Thick volumetric neon festival arches, tumbling wireframe cubes, and whipping light ribbons rush past a low-angle mainstage horizon against deep black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGateSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uNeonGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdTrapezoid(vec2 p, float w1, float w2, float he) {
  vec2 k1 = vec2(w2, he);
  vec2 k2 = vec2(w2 - w1, 2.0 * he);
  p.x = abs(p.x);
  vec2 ca = vec2(p.x - min(p.x, (p.y < 0.0) ? w1 : w2), abs(p.y) - he);
  vec2 cb = p - k1 + k2 * clamp(dot(k1 - p, k2) / dot(k2, k2), 0.0, 1.0);
  float s = (cb.x < 0.0 && ca.y < 0.0) ? -1.0 : 1.0;
  return s * sqrt(min(dot(ca, ca), dot(cb, cb)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y += 0.15;
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  vec3 accumCol = vec3(0.0);
  
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float z = mod(fi * uGateSpacing - TIME * uSpeed * 2.5, 8.0);
    if (z <= 0.1) z += 8.0;
    
    float scale = 1.6 / z;
    vec2 pArch = uv / scale;
    
    float d = abs(sdTrapezoid(pArch, 0.65, 1.1, 0.65)) - 0.035;
    float archAA = fwidth(d);
    float core = 1.0 - smoothstep(0.0, max(archAA * 2.0, 0.008), d);
    float glow = exp(-max(d, 0.0) * 16.0) * uNeonGlow;
    
    vec3 archCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.05, 0.6), sin(fi * 1.3) * 0.5 + 0.5);
    accumCol += (archCol * core * 2.2 + archCol * glow) * (1.0 / (z * 0.45 + 0.5)) * (1.0 + kick * 1.5);
  }
  
  float ribbonX = sin(uv.y * 5.0 + tLoop * 3.0) * 0.35 * (1.0 - uv.y);
  float dRibbon = abs(uv.x - ribbonX) - 0.006;
  accumCol += vec3(0.2, 1.0, 0.5) * exp(-dRibbon * 50.0) * 1.2;
  
  accumCol = accumCol / (1.0 + accumCol);
  float luma = dot(accumCol, vec3(0.2126, 0.7152, 0.0722));
  accumCol *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accumCol, alpha);
}
