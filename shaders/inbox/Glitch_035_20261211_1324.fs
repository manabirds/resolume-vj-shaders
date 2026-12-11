/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplitSpread", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float dataBeam(vec2 uv, float rowId, float tPhase) {
  float speedR = (hash11(rowId * 13.1) - 0.5) * 4.0;
  float xCoord = uv.x + speedR * tPhase;
  float cell = fract(xCoord * 12.0);
  float charActive = step(0.4, hash11(floor(xCoord * 12.0) + rowId * 9.7));
  float bar = smoothstep(0.1, 0.0, abs(uv.y)) * charActive * (1.0 - cell);
  return bar;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beatSnap = pow(0.5 + 0.5 * cos(phase * 6.2831853), 8.0) * glitchIntensity;

  // Stepped quantized glitch displacement
  float sliceId = floor(uv.y * sliceFrequency);
  float sliceRnd = hash11(sliceId + floor(tLoop * 16.0));
  float shiftX = (step(0.75, sliceRnd) * (sliceRnd - 0.8) * 0.4) * (0.8 + beatSnap * 1.5 + audioBass * 0.5);

  vec2 p = uv;
  p.x += shiftX;

  // Stream bands
  float rowY = floor(p.y * streamDensity);
  vec2 localUV = vec2(p.x, fract(p.y * streamDensity) - 0.5);
  float split = rgbSplitSpread * (0.6 + beatSnap);

  float rVal = dataBeam(vec2(localUV.x + split, localUV.y), rowY, tLoop);
  float gVal = dataBeam(localUV, rowY, tLoop);
  float bVal = dataBeam(vec2(localUV.x - split, localUV.y), rowY, tLoop);

  // High-frequency neon data lines
  float horizLine = exp(-abs(localUV.y) * 40.0 / glowWidth) * 0.7;
  vec3 col = vec3(rVal, gVal * 0.85 + horizLine * 0.4, bVal + horizLine * 0.8);
  col.r += horizLine * 0.2;

  // Center gate frame mask
  float frameCut = smoothstep(0.9, 0.2, length(uv * vec2(0.8, 1.2)));
  col *= frameCut;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
