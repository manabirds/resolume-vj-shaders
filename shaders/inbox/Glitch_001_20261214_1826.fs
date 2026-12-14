/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "rgbSplitMax", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "blockScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "tintShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float dataStream(vec2 uv, float t) {
  vec2 grid = vec2(floor(uv.x * streamDensity), floor(uv.y * 12.0));
  float rnd = hash(grid + vec2(floor(t * 8.0), 0.0));
  float charMask = step(0.65, rnd);
  float streamScroll = fract(uv.y * 2.0 + t * (2.0 + rnd * 3.0));
  return charMask * smoothstep(1.0, 0.0, streamScroll);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Periodic quantized time for glitch stepping
  float tDiscrete = floor(TIME * speed * 12.0) / 12.0;
  float sliceBand = floor(uv.y * blockScale);
  float sliceRnd = hash(vec2(sliceBand, tDiscrete));
  
  float sliceOffset = (step(0.72, sliceRnd) * (sliceRnd - 0.5) * 2.0) * glitchIntensity * (0.5 + beat * 0.8);
  vec2 gUV = uv + vec2(sliceOffset, 0.0);

  // Chromatic RGB displacement calculation
  float split = rgbSplitMax * (glitchIntensity + beat * 0.8) * step(0.6, hash(vec2(sliceBand * 2.0, tDiscrete)));
  
  float rVal = dataStream(gUV + vec2(split, 0.0), tLoop);
  float gVal = dataStream(gUV, tLoop);
  float bVal = dataStream(gUV - vec2(split, 0.0), tLoop);

  // Background grid wire lines
  float gridH = smoothstep(0.04, 0.0, abs(fract(gUV.y * 16.0) - 0.5));
  float scanline = sin(gl_FragCoord.y * 1.5) * 0.15;

  vec3 col = vec3(rVal, gVal, bVal) * 1.3;
  col += vec3(gridH * 0.15) * vec3(0.0, 0.8, 1.0);
  col -= scanline;
  col = col / (1.0 + col * 0.25);

  gl_FragColor = vec4(col, 1.0);
}
