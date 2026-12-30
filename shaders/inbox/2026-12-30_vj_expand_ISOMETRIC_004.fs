/*{
  "DESCRIPTION": "ISOMETRIC_004 - Transparent isometric wireframe rings & laser scan grid v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ISOMETRIC", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.6, "MIN": 1.8, "MAX": 7.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.40, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.08, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.28, 0.85, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.38, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  // Isometric skewed coordinates for Layer 3 wireframe overlay
  vec2 p = vec2(uv.x * 0.866025 + uv.y * 1.5, -uv.x * 0.866025 + uv.y * 1.5) * uScale;
  p += vec2(-t * 0.38, t * 0.26);


  vec2 cell = floor(p);
  vec2 f = fract(p) - 0.5;


  // Sharp hexagonal/isometric wireframe lattice
  float dA = abs(f.x - 0.48);
  float dB = abs(f.x + 0.48);
  float dC = abs(f.y - 0.48);
  float dD = abs(f.y + 0.48);
  float gridDist = min(min(dA, dB), min(dC, dD));
  float wire = exp(-gridDist * 28.0);
  float wireHalo = exp(-gridDist * 7.5) * 0.42;


  // Diagonal laser scan beam sweeping across isometric plane
  float scanPhase = fract((cell.x + cell.y) * 0.14 - t * 0.55);
  float scanBeam = exp(-abs(scanPhase - 0.5) * 16.0);


  // Floating diamond nodes at cell vertices
  float nodeDist = length(f);
  float pulse = 0.22 + 0.10 * sin(t * 2.8 + cell.x * 1.7 + cell.y * 2.3) + 0.08 * uAudioLow;
  float ring = exp(-abs(nodeDist - pulse) * 26.0);
  float core = exp(-nodeDist * 20.0) * 0.85;


  vec3 col = vec3(0.0);
  col += uColorA.rgb * (wire * 1.25 + wireHalo);
  col += uColorB.rgb * (ring * 1.45 + core * 0.8) * (0.85 + 0.55 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.4) * scanBeam * (wire * 1.8 + 0.28) * (0.8 + 0.6 * uAudioLow);


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.42, peak);
  gl_FragColor = vec4(finalCol, alpha);
}