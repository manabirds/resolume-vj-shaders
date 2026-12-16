/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "chromaOffset", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "streamGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float streamPattern(vec2 p, float timeLoop) {
  float stream = 0.0;
  vec2 grid = floor(p * vec2(18.0, 50.0));
  float rnd = hash11(grid.x * 71.3 + grid.y * 37.1);
  if (rnd > 0.45) {
    float flow = fract(p.y * 4.0 - timeLoop * 3.0 + rnd);
    stream = smoothstep(0.1, 0.0, abs(fract(p.x * 18.0) - 0.5)) * smoothstep(0.8, 0.0, flow);
  }
  return stream;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Horizontal slice glitch displacement
  float sliceId = floor((uv.y + 1.0) * sliceDensity);
  float sliceRand = hash11(sliceId + floor(phase * 8.0) * 11.7);
  float shift = 0.0;
  if (sliceRand > 0.7) {
    shift = (sliceRand - 0.7) * distortion * sin(tLoop * 6.2831853 + sliceId);
  }
  uv.x += shift;

  // RGB chromatic displacement split for data streams
  float split = chromaOffset * (1.0 + beat * 0.8);
  float r = streamPattern(uv + vec2(-split, 0.0), tLoop);
  float g = streamPattern(uv, tLoop);
  float b = streamPattern(uv + vec2(split, 0.0), tLoop);

  // Laser horizontal raster scanline accents
  float scanline = sin(uv.y * 120.0 + tLoop * 50.0) * 0.5 + 0.5;
  r += scanline * 0.15 * step(0.85, sliceRand);
  b += scanline * 0.25 * step(0.8, sliceRand);

  vec3 col = vec3(r, g, b) * streamGlow * 1.5;
  col += vec3(b * 0.4, r * 0.2, g * 0.5) * beat;

  // Strict Layer 3 Alpha convention
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
