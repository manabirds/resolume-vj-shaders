/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-energy Cyberpunk Lasers for Layer 3 Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "strobeFreq", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 10.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  // Perspective perspective tunnel transform
  float radius = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Laser sweep angles
  float rayAngle = sin(angle * floor(beamDensity * 0.5) + t * 2.0) * 0.5;
  float beamPattern = abs(sin(angle * beamDensity + sin(t * 3.0) * 2.0));
  
  // Volumetric beam intensity calculation
  float beam = laserWidth / (abs(beamPattern - 0.5) + laserWidth);
  beam *= smoothstep(0.05, 0.8, radius);
  
  // Speeding grid lines
  float zGrid = fract(1.0 / (radius + 0.05) - t * tunnelSpeed);
  float gridLine = smoothstep(0.05, 0.0, abs(zGrid - 0.5) - 0.45);
  
  // Energy Pulses
  float pulse = sin(radius * 20.0 - t * 8.0) * 0.5 + 0.5;
  
  // Color assignment with shifting hues
  float baseHue = fract(hueShift + angle / 6.28318 + t * 0.1);
  vec3 colorA = hsv2rgb(vec3(baseHue, 0.9, 1.0));
  vec3 colorB = hsv2rgb(vec3(fract(baseHue + 0.33), 0.8, 1.0));
  
  vec3 finalColor = mix(colorA, colorB, pulse) * beam * glowIntensity;
  finalColor += colorB * gridLine * (1.0 - radius) * glowIntensity * 0.5;
  
  // Optional safe strobe (default 0.0)
  if (strobeFreq > 0.01) {
    finalColor *= step(0.5, fract(TIME * strobeFreq));
  }
  
  // Soft compression for peak neon light
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  // Black background alpha mask for Layer 3 Add/Screen blending
  float alpha = clamp(max(max(finalColor.r, finalColor.g), finalColor.b), 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, alpha);
}