/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatTrig = pow(0.5 + 0.5 * cos(phase * 6.2831853), 7.0) * (0.3 + 0.7 * audioBass);

  float blockY = floor(uv.y * sliceDensity);
  float blockRand = hash11(blockY + floor(tLoop * 4.0));
  float glitchActive = step(0.68 - beatTrig * 0.25, blockRand);
  float shiftOffset = (hash11(blockY * 1.7) - 0.5) * rgbSplit * glitchActive;

  vec2 streamUv = uv;
  streamUv.x += shiftOffset;
  float streamY = fract(streamUv.y * 3.0 - tLoop * streamSpeed * 0.1);
  float charBlock = hash21(vec2(floor(streamUv.x * 32.0), floor(streamUv.y * 40.0)));
  float dataBit = step(0.72, charBlock) * smoothstep(0.0, 0.5, streamY);

  float rVal = step(0.3, fract((uv.x + shiftOffset * 1.5) * 8.0)) * dataBit;
  float gVal = step(0.3, fract(uv.x * 8.0)) * dataBit;
  float bVal = step(0.3, fract((uv.x - shiftOffset * 1.5) * 8.0)) * dataBit;

  vec3 col = vec3(0.0);
  col += cyanColor.rgb * vec3(0.0, gVal, bVal) * glowIntensity;
  col += magentaColor.rgb * vec3(rVal, 0.0, bVal * 0.5) * glowIntensity;

  float lineScan = sin(uv.y * 180.0 + tLoop * 10.0) * 0.15;
  col += vec3(lineScan * glitchActive);

  float centerReticle = smoothstep(0.003, 0.0, abs(length(uv) - 0.35)) * glitchActive;
  col += vec3(1.0, 1.0, 1.0) * centerReticle * 1.2;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
