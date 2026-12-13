/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Saturation Psychedelic Neon Plasma Vortex",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.6, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.85, 0.0, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(loopAngle), sin(loopAngle));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  // Vortex spiral coordinate distortion
  float spiral = a + r * vortexTwist - loopAngle;
  vec2 p = vec2(cos(spiral), sin(spiral)) * r;
  
  // Domain Warped Plasma Formula
  float f1 = sin(p.x * 5.0 + tCirc.x * 2.0) * cos(p.y * 5.0 + tCirc.y * 2.0);
  float f2 = cos((p.x + f1) * 4.0 - tCirc.y * 3.0);
  float f3 = sin((p.y + f2) * 4.0 + tCirc.x * 3.0 + beatPulse * 0.5);
  
  float pattern = f1 + f2 + f3;
  
  // High-saturation vivid color ramp
  vec3 c1 = primaryColor.rgb;
  vec3 c2 = secondaryColor.rgb;
  vec3 c3 = vec3(0.1, 0.9, 1.0);
  
  vec3 col = mix(c1, c2, sin(pattern * 1.5 + loopAngle) * 0.5 + 0.5);
  col = mix(col, c3, cos(pattern * 2.0) * 0.5 + 0.5);
  col *= (0.7 + 0.4 * sin(pattern * 4.0 + beatPulse));
  
  // Central vortex eye glow
  col += c2 * (0.015 / (r + 0.03)) * pulseGlow;
  
  col = pow(col, vec3(1.0 / colorSaturation));
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.2), 1.0);
}
