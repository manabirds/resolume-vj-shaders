/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "lineDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
float hash12(vec2 p) {
  p = fract(p * vec2(443.897, 441.423));
  p += dot(p, p.yx + 19.19);
  return fract(p.x * p.y);
}

float dataBeam(vec2 p, float offset, float t) {
  vec2 pos = p + vec2(offset, 0.0);
  float row = floor(pos.y * lineDensity);
  float h = hash12(vec2(row, floor(t * 8.0)));
  float move = fract(pos.x * 2.0 + t * 4.0 * (h > 0.5 ? 1.0 : -1.0) + h);
  float stream = step(0.65, move) * step(0.4, h);
  float scan = abs(sin(pos.y * lineDensity * 3.14159265));
  return stream * pow(scan, 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  
  float sliceBand = floor(uv.y * sliceFrequency);
  float sliceH = hash12(vec2(sliceBand, floor(t * 4.0)));
  float sliceOffset = (sliceH > 0.7) ? (sliceH - 0.7) * 0.3 * sin(t * 3.0) : 0.0;
  sliceOffset *= (1.0 + 1.5 * audioBass);
  uv.x += sliceOffset;

  float rVal = dataBeam(uv, rgbSplit, t);
  float gVal = dataBeam(uv, 0.0, t);
  float bVal = dataBeam(uv, -rgbSplit, t);

  vec3 col = vec3(rVal, gVal * 0.9, bVal * 1.2) * glowIntensity;
  float centerCross = smoothstep(0.015, 0.0, abs(uv.x)) + smoothstep(0.015, 0.0, abs(uv.y));
  col += vec3(0.0, 0.9, 1.0) * centerCross * (0.2 + 0.3 * audioHigh);

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
