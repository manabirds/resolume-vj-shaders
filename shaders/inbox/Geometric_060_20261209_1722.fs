/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Kaleidoscopic Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4 + phase * 0.25;
  
  // Distance and Angle
  float r = length(st) * scale;
  float a = atan(st.y, st.x);
  
  // Kaleidoscope symmetry
  float N = floor(sides);
  float sector = 2.0 * PI / N;
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  
  // Tunnel transform
  vec2 uv = vec2(1.0 / (r + 0.05) + t * 2.0, a + r * twist - t);
  
  // Audio boost
  float bass = audioBass * 0.5;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.28318), 4.0);
  
  // Geometric patterns
  float pattern1 = abs(sin(uv.x * 4.0) * cos(uv.y * N));
  float pattern2 = abs(sin(uv.x * 8.0 + uv.y * 2.0));
  float shape = smoothstep(0.02, 0.0, abs(pattern1 - 0.3) - 0.02);
  float rings = smoothstep(0.03, 0.0, abs(sin(r * 20.0 - t * 4.0)) - 0.05);
  
  // Accumulate glow & geometry
  float field = (shape * 1.5 + rings * 0.8) * (1.0 + bass + beat * 0.4);
  float depthFade = smoothstep(3.0, 0.2, r);
  field *= depthFade;
  
  // Color assignment
  vec3 baseCol = primaryColor.rgb;
  vec3 hsvCol = hsv2rgb(vec3(fract(hueShift + r * 0.2 - t * 0.1), 0.8, 1.0));
  vec3 finalColor = mix(baseCol, hsvCol, 0.6) * field * glowIntensity;
  
  // Center Masking to protect center framed visuals
  finalColor *= smoothstep(0.08, 0.25, r);
  
  // Anti-whiteout clamp
  finalColor = min(finalColor, vec3(1.2));
  
  // Layer 3 Max Alpha for clean blending
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, alpha);
}