/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "dataStreamSpeed", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryGlitchColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float dataBlock(vec2 p, float t) {
  vec2 id = floor(p);
  float h = hash11(id.x * 12.9898 + id.y * 78.233 + floor(t * 4.0));
  return step(0.7, h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  
  float sliceId = floor((uv.y + 1.0) * sliceFrequency * 0.5);
  float sliceH = hash11(sliceId + floor(sin(t) * 8.0));
  float sliceShift = step(0.65, sliceH) * (sliceH - 0.5) * splitAmount * (1.0 + bass * 2.0);
  
  vec2 uvR = uv + vec2(sliceShift + splitAmount * 0.5, 0.0);
  vec2 uvG = uv + vec2(sliceShift, 0.0);
  vec2 uvB = uv + vec2(sliceShift - splitAmount * 0.5, 0.0);
  
  vec2 streamP = vec2(uv.x * gridDensity, uv.y * gridDensity * 0.5 + sin(t) * dataStreamSpeed * 5.0);
  float stream = dataBlock(streamP, t);
  
  float rChan = step(0.2, abs(sin(uvR.x * 6.0 + t))) * (0.4 + 0.6 * stream);
  float gChan = step(0.2, abs(sin(uvG.y * 6.0 - t))) * (0.3 + 0.7 * stream);
  float bChan = step(0.2, abs(cos(length(uvB) * 8.0 - t * 2.0))) * (0.5 + 0.5 * stream);
  
  vec3 col = vec3(rChan, gChan, bChan);
  vec3 neon = primaryGlitchColor.rgb * stream * (1.2 + bass);
  col = mix(col, neon, 0.5);
  
  float scanline = sin(uv.y * 200.0) * 0.08;
  col -= scanline;
  col = col / (1.0 + col * 0.3);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
