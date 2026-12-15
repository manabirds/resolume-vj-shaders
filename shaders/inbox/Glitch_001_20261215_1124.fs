/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "chromaticSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.4, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Horizontal slice displacement (audio & time driven)
  float sliceBand = floor(uv.y * 14.0 * sliceFrequency);
  float sliceSeed = hash12(vec2(sliceBand, floor(timeAng * 3.0)));
  float sliceOffset = (sliceSeed > 0.75 ? (sliceSeed - 0.75) * 0.25 : 0.0) * (1.0 + bassKick * 1.5);
  vec2 p = uv;
  p.x += sliceOffset;

  // Cyber Data Columns
  vec2 grid = vec2(floor(p.x * dataDensity), p.y);
  float colRand = hash12(vec2(grid.x, 1.73));
  float streamSpeed = (0.5 + colRand * 1.5);
  float streamY = fract(p.y * 3.0 + timeAng * streamSpeed + colRand);
  float charBlock = step(0.65, streamY) * step(0.1, fract(p.x * dataDensity));

  // RGB Chromatic Separation Sampling
  float split = chromaticSplit * (1.0 + audioHigh * 1.5);
  float rStream = step(0.65, fract((p.y + split) * 3.0 + timeAng * streamSpeed + colRand));
  float gStream = charBlock;
  float bStream = step(0.65, fract((p.y - split) * 3.0 + timeAng * streamSpeed + colRand));

  vec3 streamCol = vec3(rStream, gStream, bStream);
  
  // Color tint
  vec3 tint = mix(laserColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(grid.x * 0.3 + timeAng + hueShift * 6.2831853));
  streamCol *= tint;

  // Scanline Grid Overlay
  float scanline = 0.85 + 0.15 * sin(gl_FragCoord.y * 1.5);
  streamCol *= scanline;

  // Fast cutting laser pulse beam
  float laserBeam = 0.003 / (abs(p.y - sin(timeAng) * 0.35) + 0.008);
  streamCol += accentColor.rgb * laserBeam * (0.8 + bassKick);

  streamCol = streamCol / (1.0 + streamCol * 0.3);
  gl_FragColor = vec4(clamp(streamCol, 0.0, 1.0), 1.0);
}
