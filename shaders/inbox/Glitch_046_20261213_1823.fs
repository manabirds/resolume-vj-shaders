/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "rgbSplitAmp", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "pulseTrigger", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float sampleStream(vec2 uv, float t) {
  vec2 grid = vec2(floor(uv.x * 20.0), floor(uv.y * sliceDensity));
  float rnd = hash21(grid);
  float stream = step(0.65, fract(rnd * 13.0 + uv.y * dataDensity - t * 4.0));
  float block = step(0.7, sin(grid.y * 1.7 + t * 6.2831853));
  return stream * block;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseTrigger + audioBass * 0.3;

  // Horizontal slice displacement (looping via hash of trig)
  float sliceIndex = floor((uv.y + 1.0) * sliceDensity * 0.5);
  float sliceRand = hash11(sliceIndex + floor(tCircle.x * 3.0));
  float displace = (step(0.7, sliceRand) * 2.0 - 1.0) * sliceRand * (rgbSplitAmp * 0.8 + beat * 0.03);

  vec2 uvR = uv + vec2(displace + rgbSplitAmp * 0.5, 0.0);
  vec2 uvG = uv + vec2(displace, 0.0);
  vec2 uvB = uv + vec2(displace - rgbSplitAmp * 0.5, 0.0);

  float rVal = sampleStream(uvR, t);
  float gVal = sampleStream(uvG, t);
  float bVal = sampleStream(uvB, t);

  // Central reticle glitch box
  vec2 boxUV = abs(uv + vec2(displace * 0.5, 0.0));
  float box = step(boxUV.x, 0.35) * step(boxUV.y, 0.35);
  float boxEdge = (step(abs(boxUV.x - 0.35), 0.015) * step(boxUV.y, 0.35)) +
                  (step(abs(boxUV.y - 0.35), 0.015) * step(boxUV.x, 0.35));

  vec3 col = vec3(rVal, gVal, bVal) * (1.2 + beat * 0.8);
  col += boxEdge * vec3(0.0, 1.0, 0.9) * (0.8 + 0.5 * sin(tCircle.y * 4.0));

  // Scanline dark bands
  col *= 0.85 + 0.15 * sin(gl_FragCoord.y * 1.5);
  
  col = col / (1.0 + col * 0.3);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
