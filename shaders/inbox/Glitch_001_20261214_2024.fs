/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Energy Cyberpunk RGB Split & Glitch Stream Main Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchFrequency", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "rgbSplitMax", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 10.0, "MAX": 50.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

float blockNoise(vec2 p) {
  vec2 i = floor(p);
  return hash11(i.x + i.y * 57.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  // Periodic quantized glitch triggers tied to BPM
  float beatTrigger = pow(sin(phase * 3.14159265), 8.0) * (0.5 + 0.5 * audioBass);
  float sliceBand = floor(uv.y * (14.0 * glitchFrequency) + cLoop.y * 3.0);
  float sliceH = hash11(sliceBand + floor(TIME * 6.0));
  float isGlitchSlice = step(0.65, sliceH) * beatTrigger;

  float xOffset = (sliceH - 0.5) * sliceDisplacement * isGlitchSlice;
  vec2 shiftedUV = uv + vec2(xOffset, 0.0);

  // Data stream vertical matrix
  float colIndex = floor(shiftedUV.x * streamDensity);
  float streamSpeed = (hash11(colIndex) * 3.0 + 2.0);
  float rowVal = fract(shiftedUV.y * 18.0 - (loopT * streamSpeed) / 6.2831853 * 8.0);
  float streamChar = step(0.4, hash11(floor(shiftedUV.y * 18.0) + colIndex * 33.0)) * smoothstep(0.9, 0.0, rowVal);

  // Concentric cyber reticles & tunnel grid
  float r = length(shiftedUV);
  float gridLine = smoothstep(0.03, 0.0, abs(fract(r * 6.0 - loopT * 1.5) - 0.5));
  float angularLine = smoothstep(0.04, 0.0, abs(sin(atan(shiftedUV.y, shiftedUV.x) * 12.0)));

  float content = gridLine * 0.7 + angularLine * 0.5 + streamChar * 0.8;

  // RGB Split extraction
  float split = rgbSplitMax * (0.3 + 0.7 * isGlitchSlice + 0.3 * audioMed);
  float rChan = content + smoothstep(0.04, 0.0, abs(length(shiftedUV + vec2(split, 0.0)) - 0.45));
  float gChan = content + smoothstep(0.04, 0.0, abs(length(shiftedUV) - 0.45));
  float bChan = content + smoothstep(0.04, 0.0, abs(length(shiftedUV - vec2(split, 0.0)) - 0.45));

  vec3 col = vec3(rChan, gChan * 0.85, bChan * 1.3);
  col += vec3(0.0, 1.0, 0.8) * streamChar * 0.6;
  // Hue shift
  float angCol = atan(col.g, col.r) + hueShift * 6.2831853;
  col.rg = vec2(cos(angCol), sin(angCol)) * length(col.rg);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
