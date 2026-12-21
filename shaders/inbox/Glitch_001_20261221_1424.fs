/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic cyber data stream with RGB slice displacement and scanwaves.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "lineDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }
  ]
}*/
float hash1D(float p) {
  p = fract(p * 0.1031);
  p *= p + 19.19;
  return fract(p * p * 2.0);
}

float dataBlock(vec2 p, float t) {
  vec2 grid = floor(p);
  float rnd = hash1D(grid.y * 123.45 + floor(t * 8.0));
  float bar = step(0.65, hash1D(grid.x + grid.y * 31.1 + rnd));
  float scan = sin(p.y * 0.5 + t * 4.0);
  return bar * step(0.0, scan);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;

  float sliceY = floor(uv.y * 12.0);
  float sliceShift = (hash1D(sliceY + floor(t * 10.0)) - 0.5) * 0.15;
  uv.x += sliceShift * step(0.7, hash1D(sliceY * 9.1));

  vec2 gridUV = vec2(uv.x * lineDensity, uv.y * lineDensity * 0.5);

  float r = dataBlock(gridUV + vec2(splitOffset * 50.0, 0.0), t);
  float g = dataBlock(gridUV, t);
  float b = dataBlock(gridUV - vec2(splitOffset * 50.0, 0.0), t);

  vec3 col = vec3(r, g, b) * specularGlow;
  float gridLine = smoothstep(0.48, 0.5, abs(fract(gridUV.y) - 0.5));
  col *= (1.0 - gridLine * 0.4);

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
