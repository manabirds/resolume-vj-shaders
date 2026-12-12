/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glitchColorA", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "glitchColorB", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.4, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Horizontal slice block displacement
  float sliceIdx = floor((uv.y + 1.0) * 12.0);
  float sliceRand = hash11(sliceIdx + floor(t * 4.0));
  float offset = (step(0.8, sliceRand) - 0.5) * sliceDisplacement * (1.0 + beat * 1.5);
  vec2 p = uv;
  p.x += offset;

  // Fast scrolling neon cyber data streams
  float colIdx = floor((p.x + 1.0) * streamDensity);
  float colRand = hash11(colIdx);
  float yPos = fract(p.y * 1.5 + t * (1.5 + colRand * 2.0));
  float dataBit = step(0.65, hash11(colIdx + floor(yPos * 20.0)));
  float stream = dataBit * exp(-yPos * 3.0) * smoothstep(0.9, 0.0, abs(p.x));

  // Horizontal digital scan pulses
  float beamLine = exp(-abs(p.y - sin(t * 2.0) * 0.45) * 40.0) * (0.7 + beat * 0.8);

  vec3 col = vec3(0.0);
  col += glitchColorA.rgb * stream * 1.8;
  col += glitchColorB.rgb * beamLine * 1.4;
  if (abs(offset) > 0.01) {
    col += vec3(0.2, 0.5, 1.0) * 0.4;
  }
  col *= glowPower;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
