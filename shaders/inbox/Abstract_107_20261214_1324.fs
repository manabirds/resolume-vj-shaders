/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpComplexity", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  vec2 cT = vec2(cos(loopT), sin(loopT));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Vortex coordinate warp
  float twist = a + vortexTwist * exp(-r * 1.5) + loopT * 0.5;
  vec2 p = vec2(cos(twist), sin(twist)) * r * warpComplexity;
  
  // Domain warped psychedelic plasma flow
  vec2 q = vec2(0.0);
  q.x = sin(p.x + cT.x * 2.0 + p.y * 1.5);
  q.y = cos(p.y + cT.y * 2.0 + p.x * 1.2);
  
  vec2 warp = vec2(0.0);
  warp.x = sin(p.x + 3.0 * q.x + cT.y * 1.8 + beat * 0.4);
  warp.y = cos(p.y + 3.0 * q.y + cT.x * 1.8);
  
  float f = 0.5 + 0.5 * sin(length(warp) * 4.0 - loopT * 2.0);
  
  // Vivid neon chromatic palette mapping
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (hueShift + f * 1.2 + vec3(0.0, 0.33, 0.67)));
  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  col += vec3(pow(f, 3.0)) * 0.6 * glowGain * (1.0 + audioHigh * 0.8);
  
  // Edge vignette for depth balance
  col *= smoothstep(1.35, 0.4, r);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
