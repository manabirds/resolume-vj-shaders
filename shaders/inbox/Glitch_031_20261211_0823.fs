/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "lineBrightness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  float band = floor(uv.y * blockDensity);
  float h1 = hash12(vec2(band, floor(loopT * 4.0)));
  float shift = step(0.65, h1) * sin(loopT * 8.0 + band) * (rgbSplit + beat * 0.03);
  
  vec2 uvR = uv + vec2(shift, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(shift * 1.2, 0.0);
  
  float patR = step(0.48, fract(uvR.x * 12.0 + sin(loopT + uvR.y * 8.0)));
  float patG = step(0.48, fract(uvG.x * 12.0 + sin(loopT + uvG.y * 8.0)));
  float patB = step(0.48, fract(uvB.x * 12.0 + sin(loopT + uvB.y * 8.0)));
  
  float scanline = sin(uv.y * 120.0 + loopT * 10.0) * 0.5 + 0.5;
  vec3 col = vec3(patR, patG * 0.8, patB * 1.2) * scanline * lineBrightness;
  
  col = mix(col, col.gbr, hueShift);
  if (strobe > 0.01) {
    col *= (0.7 + 0.3 * sin(loopT * 32.0));
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
