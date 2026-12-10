/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "fractalDepth", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "tunnelSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "wireColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 0.8);
  
  // Polar symmetry (Kaleidoscope/Mandala)
  float N = floor(symmetry);
  a = mod(a, 6.2831853 / N) - (3.1415926 / N);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  // Tunnel coordinates
  float z = (1.0 / (r + 0.05)) + TIME * speed * tunnelSpeed;
  vec2 tUv = vec2(a * N / 3.1415926, z);
  
  // Geometric fractal pattern
  float pattern = 0.0;
  float scale = 1.0;
  for(int i = 0; i < 6; i++) {
    if (float(i) >= fractalDepth) break;
    tUv = abs(tUv * 1.5 - 0.75);
    float d = abs(sin(tUv.x * 3.1415 + tUv.y * 3.1415 + TIME * speed));
    pattern += smoothstep(0.08, 0.0, d) / scale;
    scale *= 1.4;
  }
  
  // Center glow and geometric rings
  float rings = abs(sin(r * 20.0 - TIME * speed * 4.0 + beat * 2.0));
  rings = smoothstep(0.05, 0.0, rings);
  
  // Color mapping
  vec3 col = hsv2rgb(vec3(hueShift + z * 0.05 + beat * 0.1, 0.85, 1.0));
  col = mix(col, wireColor.rgb, 0.5);
  
  vec3 finalCol = col * pattern * glowIntensity * 2.5;
  finalCol += wireColor.rgb * rings * 0.6;
  
  // Center camera safe black pit
  finalCol *= smoothstep(0.02, 0.2, r);
  // Outer edge dark fade
  finalCol *= smoothstep(1.5, 0.3, r);
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
