/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4 + phase * 0.5;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Kaleidoscope symmetry
  float N = floor(symmetry);
  float side = 6.2831853 / N;
  a = mod(a, side) - side * 0.5;
  a = abs(a);
  
  // Logarithmic spiral conversion for tunnel depth
  vec2 p = vec2(a, log(r + 0.001) * 0.5);
  p.y -= t * 0.5;
  p.x += sin(p.y * 3.0 + t) * twist * 0.2;
  
  // Audio reactivity
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float audioPulse = 1.0 + audioBass * 0.5 + beat * 0.2;
  p *= complexity * audioPulse;
  
  // Sacred Geometry Pattern (Fractal folding)
  vec3 color = vec3(0.0);
  float d = 0.0;
  for(int i = 0; i < 4; i++) {
    p = abs(p) / dot(p, p) - vec2(0.7);
    d += abs(p.x) + abs(p.y);
  }
  
  // Wireframe rings and glowing edges
  float ring = abs(sin(r * 20.0 - t * 4.0 + audioMed * 3.0));
  float grid = smoothstep(0.02, 0.0, abs(sin(d * 3.14159)));
  float centerGlow = exp(-r * 3.0);
  
  // Color layering
  vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(r * 4.0 - t + hueShift * 6.28) * 0.5 + 0.5);
  baseCol = hsv2rgb(vec3(fract(hueShift + r * 0.2 + t * 0.05), 0.8, 1.0)) * baseCol;
  
  // Combine lighting and structure
  vec3 finalCol = baseCol * (grid * 1.5 + ring * 0.5) * glowIntensity;
  finalCol += secondaryColor.rgb * centerGlow * 1.2;
  finalCol *= smoothstep(0.0, 0.05, r); // Keep central axis defined
  
  // Depth fading
  finalCol *= exp(-r * 0.8);
  
  // High luminance preservation
  finalCol = mix(finalCol, vec3(1.0), pow(clamp(finalCol, 0.0, 1.0), vec3(3.0)) * 0.5);

  gl_FragColor = vec4(finalCol, 1.0);
}