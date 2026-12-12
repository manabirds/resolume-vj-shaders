/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber Data Glitch Stream",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "sliceDisplace", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.01, "MAX": 0.4 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float sliceIdx = floor(uv.y * 14.0);
  float sliceRand = hash11(sliceIdx + floor(mod(TIME * speed * 2.0, 8.0)));
  float shift = step(0.65, sliceRand) * (sliceRand - 0.5) * sliceDisplace * (1.0 + beatPulse);
  uv.x += shift;

  float colId = floor(uv.x * streamDensity);
  float colRand = hash11(colId);
  float streamY = fract(uv.y * 1.5 - t * (1.0 + colRand * 2.0));
  float streamHead = smoothstep(0.98, 1.0, streamY);
  float streamTrail = streamY * smoothstep(0.0, 0.98, streamY);

  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float cShift = (float(c) - 1.0) * 0.015 * (1.0 + beatPulse * 2.0);
    float pLine = smoothstep(0.03, 0.0, abs(fract((uv.x + cShift) * streamDensity) - 0.5));
    col[c] = pLine * (streamHead * 2.0 + streamTrail * 0.6);
  }

  float scanline = sin(gl_FragCoord.y * 1.5) * 0.15 + 0.85;
  col *= scanline;

  vec3 lCol = laserColor.rgb;
  if (hueShift > 0.0) lCol = mix(lCol, lCol.brg, hueShift);

  col = col * lCol * glowIntensity * (1.0 + beatPulse * 0.7);
  if (strobe > 0.01) {
    col *= (1.0 + strobe * sin(TIME * 40.0));
  }
  col = clamp(col, 0.0, 1.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
