/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Eleven luminous plumb-bob orbs hang from slender hairline tethers along the upper edge, swinging in coprime gravity ratios that snap periodically into sinuous serpentine waves.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// Segment SDF
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float midPulse = shapeAudio(uAudioMid);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  vec3 col = vec3(0.0);
  const int MAX_ORBS = 20;
  float activeCount = clamp(uOrbCount, 6.0, 20.0);
  
  float yPivot = 0.42;
  float span = 0.85;
  
  for (int i = 0; i < MAX_ORBS; i++) {
    if (float(i) >= activeCount) break;
    
    float fi = float(i) / (activeCount - 1.0);
    float pivotX = (fi - 0.5) * span;
    vec2 pivot = vec2(pivotX, yPivot);
    
    // Harmonic coprime pendular frequency
    float freq = 1.0 + float(i) * uDetune;
    float angle = sin(t * freq) * 0.48;
    
    float rodLength = 0.62;
    vec2 bob = pivot + vec2(sin(angle), -cos(angle)) * rodLength;
    
    // Hairline suspension tether
    float dLine = sdSegment(uv, pivot, bob);
    float fwLine = max(fwidth(dLine), 0.0006);
    float lineInt = smoothstep(0.0015 + fwLine, 0.0015 - fwLine, dLine) * 0.4;
    
    // Luminous plumb-bob orb
    float dOrb = length(uv - bob);
    float rOrb = uOrbSize * (1.0 + midPulse * 0.4);
    float fwOrb = max(fwidth(dOrb), 0.0008);
    float orbSolid = smoothstep(rOrb + fwOrb, rOrb - fwOrb, dOrb);
    float orbHalo = exp(-dOrb * 50.0 / max(uOrbSize * 4.0, 0.01)) * (1.0 + midPulse * 1.5);
    
    // Color palette assignment: cyan/violet gradient along array
    vec3 cOrb = mix(vec3(0.0, 0.85, 1.0), vec3(0.65, 0.2, 1.0), fi);
    vec3 cCore = vec3(1.0, 1.0, 1.0);
    
    col += lineInt * cOrb * 0.6;
    col += orbSolid * cCore * 1.8 + orbHalo * cOrb * 1.4;
  }
  
  // Black floor cut & Tonemapping
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
