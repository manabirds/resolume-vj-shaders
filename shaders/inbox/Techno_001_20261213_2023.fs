/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Architectural Steel Blast Gates with Laser Red Accents",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "monolithWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "steelColor", "TYPE": "color", "DEFAULT": [0.55, 0.58, 0.62, 1.0] },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  // Mirror symmetry for monolithic brutality
  vec2 suv = abs(uv);
  
  // Sliding Blast Gate Motion
  float slide = sin(loopAngle) * 0.08;
  float gateD = max(suv.x - monolithWidth - slide, suv.y - 0.65);
  
  // Horizontal structural girder trusses
  float girder = abs(mod(suv.y + 0.05, 0.2) - 0.1) - 0.02;
  float monolithSdf = max(gateD, girder);
  
  vec3 col = vec3(0.0);
  
  if (monolithSdf < 0.0) {
    // Brushed Metal Shading with Orbiting 3D Point Light
    vec2 n2D = normalize(vec2(dFdx(monolithSdf), dFdy(monolithSdf)) + vec2(0.0001));
    vec3 N = vec3(n2D, 0.8);
    vec3 L = normalize(vec3(cos(loopAngle), 0.5, 0.7));
    
    float diff = max(0.0, dot(N, L));
    float spec = pow(max(0.0, dot(reflect(-L, N), vec3(0.0, 0.0, 1.0))), 8.0);
    col = steelColor.rgb * (0.3 + 0.7 * diff) + vec3(spec * 0.5);
  }
  
  // Laser-Red Industrial Warning Edges
  float edgeGlow = 0.005 / (abs(monolithSdf) + 0.004);
  col += laserColor.rgb * edgeGlow * neonGlow * (0.8 + 0.5 * beatPulse);
  
  // Central High-Intensity Techno Warning Beacon
  float beacon = 0.006 / (abs(suv.x) + 0.008) * smoothstep(0.4, 0.0, suv.y);
  col += laserColor.rgb * beacon * (0.5 + 0.5 * beatPulse);
  
  // Structural wireframe accents
  float gridLine = smoothstep(0.006, 0.0, abs(suv.x - (monolithWidth + slide)));
  col += vec3(0.9) * gridLine * 0.4;
  
  if (hueShift > 0.001) {
    col = mix(col, col.gbr, hueShift);
  }
  
  col = clamp(col, 0.0, 1.2);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
