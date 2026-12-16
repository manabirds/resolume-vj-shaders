/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metalExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "industrialNoise", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] },
    { "NAME": "monolithColor", "TYPE": "color", "DEFAULT": [0.2, 0.22, 0.25, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.015, 0.015, 0.02);
  
  // Interlocking Brutalist Sliding Blast Gates (Mirror Symmetric)
  float gateSlide = sin(tLoop) * 0.22 * gateWidth;
  vec2 symUv = vec2(abs(uv.x) - (0.55 + gateSlide), uv.y);
  
  // Monolith Columns
  float dPillar = sdBox(symUv, vec2(0.24, 0.95));
  
  // Repeating Industrial Structural Ribs
  float yRib = mod(uv.y + 0.1 * sin(tLoop * 0.5), 0.15) - 0.075;
  float dRibs = max(dPillar, abs(yRib) - 0.015);
  
  // 2.5D Surface Normal & Steel Shading
  if (dPillar < 0.05) {
    vec2 N2d = normalize(vec2(smoothstep(-0.02, 0.02, symUv.x), smoothstep(-0.02, 0.02, symUv.y)));
    vec3 N = normalize(vec3(N2d, 0.5));
    vec3 L = normalize(vec3(cos(tLoop), 0.7, 0.8));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 16.0);
    
    // Brushed Metal Striations
    float striation = sin(uv.y * 320.0) * 0.08 * industrialNoise;
    
    vec3 steel = monolithColor.rgb * (0.2 + 0.8 * diff + striation) * metalExposure + vec3(0.9, 0.92, 0.95) * spec * 0.5;
    col = mix(col, steel, smoothstep(0.01, -0.01, dPillar));
    
    // Rim Light Cut
    float rimEdge = smoothstep(0.02, 0.0, abs(dPillar));
    col += laserColor.rgb * rimEdge * 0.6 * laserGlow;
  }
  
  // Piercing Center Laser Beam Line
  float laserCore = abs(uv.x) - (0.003 + 0.002 * beatPulse);
  float laserBeamGlow = exp(-laserCore * 35.0) * (0.8 + 1.2 * beatPulse);
  col += laserColor.rgb * laserBeamGlow * laserGlow;
  
  // Horizontal Strobe Laser Slits
  for (int j = -3; j <= 3; j++) {
    float yPos = float(j) * 0.22;
    float dHBeam = abs(uv.y - yPos) - 0.002;
    float hGlow = exp(-dHBeam * 60.0) * smoothstep(0.7, 0.1, abs(uv.x));
    col += laserColor.rgb * hGlow * 0.35 * laserGlow;
  }
  
  // Contrast & Gamma Tonemap
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
