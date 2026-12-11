/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  // Beat-synced step displacement
  float beatJump = floor(loopProgress * 32.0);
  float sliceId = floor(uv.y * sliceDensity);
  float sliceRand = hash11(sliceId + beatJump);
  
  float displace = 0.0;
  if (sliceRand > 0.65) {
    displace = (hash11(sliceId * 3.7 + beatJump) - 0.5) * splitAmount * 2.0;
  }
  
  // Audio FFT glitch trigger boost
  displace += (audioBass + audioHigh) * 0.02 * sin(uv.y * 50.0 + t);
  
  // Neon cyber data streams (moving digital pulses)
  float streamR = fract(uv.y * 3.0 + t * 0.5 + displace);
  float streamG = fract(uv.y * 3.0 + t * 0.5);
  float streamB = fract(uv.y * 3.0 + t * 0.5 - displace);
  
  // Horizontal laser trace lines
  float lineR = smoothstep(0.08, 0.0, abs(fract(uv.x * 6.0 + displace) - 0.5));
  float lineG = smoothstep(0.08, 0.0, abs(fract(uv.x * 6.0) - 0.5));
  float lineB = smoothstep(0.08, 0.0, abs(fract(uv.x * 6.0 - displace) - 0.5));
  
  vec3 col = vec3(
    lineR * streamR,
    lineG * streamG,
    lineB * streamB
  ) * glowPower;
  
  // Glitch blocks & blocks mask
  vec2 blockGrid = floor(vec2(uv.x * 12.0 + displace * 5.0, uv.y * sliceDensity * 0.5));
  float blockRand = hash21(blockGrid + beatJump);
  if (blockRand > 0.88) {
    col += vec3(0.0, 1.0, 0.8) * 0.8;
  }
  
  // Color cycle
  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift + col.r));
  }
  
  // Soft compression
  col = col / (1.0 + col * 0.2);
  
  // Layer 3 Overlay rule: max channel alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
