/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  float blockY = floor(uv.y * 18.0 * glitchDensity);
  float rndSlice = hash11(blockY + floor(t * 12.0));
  float xShift = (rndSlice - 0.5) * sliceDisplacement * (1.0 + beat * 2.0);
  float isGlitching = step(0.68, rndSlice);
  vec2 p = uv + vec2(xShift * isGlitching, 0.0);

  float stream = step(0.75, fract(p.x * 24.0 + hash11(floor(p.y * 36.0)) + t * 4.0));
  float lineScan = smoothstep(0.02, 0.0, abs(fract(p.y * 20.0) - 0.5) - 0.42);

  vec3 rCol = vec3(1.0, 0.1, 0.2) * (step(0.0, p.x + 0.02) - step(0.0, p.x - 0.02));
  vec3 gCol = streamColor.rgb * stream * lineScan;
  vec3 bCol = vec3(0.1, 0.4, 1.0) * (step(0.0, p.x - 0.02) - step(0.0, p.x - 0.06));

  vec3 col = (rCol + gCol + bCol) * glowIntensity * (0.8 + 0.4 * audioHigh);
  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(6.2831853 * (col + hueShift + t * 0.2));
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
