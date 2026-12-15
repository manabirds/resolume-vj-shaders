/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed RGB Shift and Cyber Stream Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbDisplacement", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "blockiness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 50.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float dataStream(vec2 p, float t, float shift) {
  p.x += shift;
  float colId = floor(p.x * streamDensity);
  float colRand = hash12(vec2(colId, 4.21));
  float speedMod = 2.0 + colRand * 5.0;
  float yPos = fract(p.y * 3.0 - t * speedMod + colRand);
  float block = floor(p.y * blockiness);
  float cellRand = hash12(vec2(colId, block + floor(t * 8.0)));
  float stream = exp(-yPos * 12.0) * step(0.35, cellRand);
  return stream;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + audioBass * audioBoost);

  float sliceBand = floor(uv.y * sliceFrequency);
  float sliceNoise = hash12(vec2(sliceBand, floor(sin(t) * 12.0 + tLoop * 10.0)));
  float sliceShift = (sliceNoise - 0.5) * 0.12 * step(0.65, sliceNoise) * (1.0 + beat * 2.0);
  vec2 shiftedUV = uv + vec2(sliceShift, 0.0);

  float disp = rgbDisplacement * (1.0 + beat * 1.5);
  float rVal = dataStream(shiftedUV, t, disp);
  float gVal = dataStream(shiftedUV, t, 0.0);
  float bVal = dataStream(shiftedUV, t, -disp);

  float scanline = sin(gl_FragCoord.y * 0.75 + t * 20.0) * 0.15;
  float hudRing = abs(length(shiftedUV) - 0.55);
  float hudRingPulse = smoothstep(0.008, 0.0, hudRing) * (0.8 + beat * 1.5);

  vec3 col = vec3(rVal * 1.3, gVal * 0.9 + hudRingPulse * 0.6, bVal * 1.5 + hudRingPulse) * glowIntensity;
  col += scanline * col;
  col += vec3(0.1, 0.8, 1.0) * hudRingPulse * glowIntensity;

  col = col / (1.0 + col * 0.3);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
