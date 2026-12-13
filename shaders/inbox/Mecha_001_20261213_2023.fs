/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Detail Sci-Fi Mecha Reactor Core with Counter-rotating Gears",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "coreGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "metalColor", "TYPE": "color", "DEFAULT": [0.7, 0.75, 0.85, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  
  // Layer 1: Outer Counter-Rotating Gear Ring
  float gear1A = a + loopAngle * 0.5;
  float teeth1 = sin(gear1A * gearTeeth) * 0.035;
  float gear1D = abs(r - (0.42 + teeth1)) - 0.012;
  
  // Layer 2: Inner Clockwise Gear Ring
  float gear2A = a - loopAngle * 0.75;
  float teeth2 = sin(gear2A * (gearTeeth * 0.75)) * 0.025;
  float gear2D = abs(r - (0.28 + teeth2)) - 0.01;
  
  // 2.5D Directional Metallic Lighting on Gears
  vec3 L = normalize(vec3(cos(loopAngle), sin(loopAngle), 0.7));
  float gearShade = max(0.0, dot(vec3(cos(a), sin(a), 0.5), L));
  
  float gMask1 = smoothstep(0.008, 0.001, abs(gear1D));
  float gMask2 = smoothstep(0.008, 0.001, abs(gear2D));
  
  col += metalColor.rgb * (gearShade * 0.8 + 0.2) * (gMask1 + gMask2);
  
  // Glowing HUD Tick marks
  float ticks = step(0.92, sin(a * 48.0)) * smoothstep(0.01, 0.0, abs(r - 0.36));
  col += coreColor.rgb * ticks * 1.5;
  
  // High-Energy Reactor Plasma Ring
  float ringGlow = 0.006 / (abs(r - 0.18 - 0.02 * sin(loopAngle * 2.0)) + 0.004);
  col += coreColor.rgb * ringGlow * coreGlow * (0.8 + 0.4 * beatPulse);
  
  // Sweeping Laser Lock-On Reticle Cross
  vec2 suv = abs(uv);
  float reticle = (0.0015 / (suv.x + 0.003) + 0.0015 / (suv.y + 0.003)) * smoothstep(0.5, 0.15, r);
  col += coreColor.rgb * reticle * (0.4 + 0.6 * beatPulse);
  
  // Overcharged Plasma Core
  col += coreColor.rgb * (0.015 / (r + 0.02)) * (0.7 + beatPulse * 0.6);
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  
  col = clamp(col, 0.0, 1.2);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
