/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "plasmaComplexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "brightnessBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // 2D Domain Warped Vortex Coordinates
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  angle += r * 2.5 * vortexTwist + sin(tLoop) * 0.4;
  vec2 p = vec2(cos(angle), sin(angle)) * r * plasmaComplexity;
  
  // Circular Seamless Time Displacement
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop)) * 0.85;
  
  // Multi-frequency Harmonic Plasma Field
  float v1 = sin(p.x * 3.5 + tCircle.x + audioMed * 0.5);
  float v2 = sin(p.y * 3.5 + tCircle.y + audioHigh * 0.5);
  float v3 = sin((p.x + p.y) * 2.8 + tCircle.x * 1.5);
  float v4 = sin(length(p + tCircle) * 4.0 - tLoop * 2.0);
  
  float plasma = (v1 + v2 + v3 + v4) * 0.25;
  
  // Rich High-Saturation Neon Palette Mapping
  float h = fract(plasma * 0.75 + hueShift + 0.1 * sin(tLoop));
  float s = clamp(0.75 * colorSaturation + 0.25 * beatPulse, 0.0, 1.0);
  float v = clamp((0.7 + 0.3 * plasma + 0.2 * beatPulse) * brightnessBoost, 0.0, 1.0);
  
  vec3 col = hsv2rgb(vec3(h, s, v));
  
  // Organic Liquid Caustic Highlights
  float caustic = pow(0.5 + 0.5 * sin(plasma * 12.0 + tLoop * 2.0), 5.0);
  col += vec3(0.9, 0.95, 1.0) * caustic * 0.45;
  
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
