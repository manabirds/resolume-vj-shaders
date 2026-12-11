/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "frequency", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorCycle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vignette", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioMed * 0.4;
  
  vec2 circleT = vec2(cos(loopT), sin(loopT));
  
  // Domain Warping Iterations
  vec2 q = vec2(
    sin(uv.x * frequency + circleT.x) + cos(uv.y * frequency + circleT.y),
    cos(uv.x * frequency - circleT.y) + sin(uv.y * frequency + circleT.x)
  );
  
  vec2 r = vec2(
    sin(uv.x + q.x * warpStrength + circleT.x * 0.5),
    cos(uv.y + q.y * warpStrength + circleT.y * 0.5)
  );
  
  float f = sin(r.x * frequency + r.y * frequency + beat) * 0.5 + 0.5;
  float f2 = cos(dot(q, r) * 2.0 - loopT) * 0.5 + 0.5;
  
  // Rich psychedelic gradient mixing
  vec3 col1 = hsv2rgb(vec3(fract(hueShift + f * colorCycle), 0.85, 0.95));
  vec3 col2 = hsv2rgb(vec3(fract(hueShift + f2 * colorCycle + 0.45), 0.9, 0.8));
  vec3 col = mix(col1, col2, f2);
  
  // Organic flow iridescence ripples
  col += vec3(0.15) * sin(f * 25.0 + loopT * 2.0);
  
  // Soft vignette keeping logo placement clean in center
  col *= mix(1.0, smoothstep(1.3, 0.2, length(uv)), vignette);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
