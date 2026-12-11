/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Cyber Data Stream & Horizontal Glitch Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "dataColorA", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "dataColorB", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(float n) {
  return fract(sin(n) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopTime = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float rowId = floor(uv.y * sliceDensity);
  float rowHash = hash1(rowId + floor(loopProg * 16.0));
  float trigger = step(0.65, rowHash);

  float sliceOffset = sin(rowHash * 6.2831853 + loopTime) * 0.15 * trigger * (1.0 + beat * 1.2);
  vec2 slicedUV = uv + vec2(sliceOffset, 0.0);

  float streamY = fract(slicedUV.y * 4.0 - loopProg * 4.0 + rowHash * 0.5);
  float streamLine = smoothstep(0.04, 0.0, abs(fract(slicedUV.x * 16.0) - 0.5) - 0.45);
  float dataBit = step(0.4, fract(sin(floor(slicedUV.x * 16.0) + rowId) * 43758.5453)) * streamLine;

  vec3 col = vec3(0.0);
  float split = rgbSplit * trigger * (1.0 + beat * 2.0);
  vec3 streamCol = mix(dataColorA.rgb, dataColorB.rgb, fract(rowHash + hueShift));

  float wave = smoothstep(0.08, 0.0, abs(slicedUV.y - sin(slicedUV.x * 4.0 + loopTime) * 0.3));
  col += streamCol * (dataBit * (1.0 - streamY) * 1.5 + wave * 1.2) * glowIntensity;

  col.r += streamCol.r * smoothstep(0.05, 0.0, abs(slicedUV.x - split)) * trigger;
  col.b += streamCol.b * smoothstep(0.05, 0.0, abs(slicedUV.x + split)) * trigger;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
