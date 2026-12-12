/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.7, 0.15, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  // 8-second seamless loop
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.3;

  // Log-polar coordinate transformation for infinite tunnel
  float logR = -log(r + 0.001) * tunnelDepth + loopProg * 4.0; // moves inward 4 units per loop
  
  // N-fold rotational symmetry folding
  float n = floor(symmetry);
  float sector = 6.2831853 / n;
  float a = mod(theta + loopAngle * 0.25, sector) - 0.5 * sector;
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Sacred geometry rings & interlacing petals
  vec3 col = vec3(0.015, 0.01, 0.02);
  
  for (int i = 1; i <= 6; i++) {
    float fi = float(i);
    float rad = 0.12 * fi * (1.0 + beatPulse * 0.05);
    float dCirc = abs(r - rad);
    float circleGlow = 0.0025 / (dCirc * dCirc * 80.0 + 0.001);
    
    // Intersecting petal arches
    vec2 pArch = p - vec2(rad * 0.7, 0.0);
    float dArch = abs(length(pArch) - rad * 0.5);
    float archGlow = 0.0018 / (dArch * dArch * 100.0 + 0.001);
    
    vec3 layerCol = mix(primaryColor.rgb, accentColor.rgb, sin(fi + loopAngle) * 0.5 + 0.5);
    col += layerCol * (circleGlow + archGlow);
  }

  // Tunnel grid overlay in background
  float gridZ = sin(logR * 6.2831853);
  float gridA = sin(a * n * 2.0);
  float gridWire = smoothstep(0.92, 0.99, abs(gridZ * gridA));
  col += accentColor.rgb * gridWire * 0.35 * exp(-1.2 * r);

  // Central sacred blossom core
  float core = 0.02 / (r + 0.05) * (1.0 + beatPulse * 0.8);
  col += primaryColor.rgb * core;

  if (hueShift > 0.01) {
    float h = hueShift * 6.2831853;
    mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
               cos(h) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
               sin(h) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rot * col, 0.0, 2.0);
  }

  col *= glowIntensity;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
