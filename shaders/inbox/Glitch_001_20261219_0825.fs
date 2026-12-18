/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "lineDensity", "TYPE": "float", "DEFAULT": 45.0, "MIN": 10.0, "MAX": 100.0 },
    { "NAME": "rgbDisplace", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float getStream(vec2 p, float tCirc) {
  float block = floor(p.y * 12.0);
  float speedMod = (hash11(block) - 0.5) * 4.0;
  float xShift = p.x + speedMod * tCirc;
  float cell = floor(xShift * 8.0);
  return step(0.55, hash11(cell + block * 71.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.3);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float tLoop = sin(loopAngle);

  float scanY = floor(uv.y * lineDensity);
  float sliceStep = floor(phase * 16.0);
  float sliceNoise = hash11(scanY * 17.0 + sliceStep);
  float slice = step(1.0 - sliceFrequency * 0.4, sliceNoise) * (hash11(scanY * 43.0) - 0.5) * 0.15;
  slice *= (1.0 + beat * 1.5);

  vec2 uvr = uv + vec2(slice + rgbDisplace, 0.0);
  vec2 uvg = uv + vec2(slice, 0.0);
  vec2 uvb = uv + vec2(slice - rgbDisplace, 0.0);

  float rVal = getStream(uvr, tLoop) + smoothstep(0.48, 0.5, sin(uvr.y * lineDensity * 3.141592));
  float gVal = getStream(uvg, tLoop) + smoothstep(0.48, 0.5, sin(uvg.y * lineDensity * 3.141592));
  float bVal = getStream(uvb, tLoop) + smoothstep(0.48, 0.5, sin(uvb.y * lineDensity * 3.141592));

  vec3 col = vec3(rVal * 0.9, gVal * 0.6, bVal * 1.1) * glowIntensity;
  float vignette = smoothstep(1.2, 0.3, length(uv));
  col *= vignette;

  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + col.r);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
