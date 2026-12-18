/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 64.0 },
    { "NAME": "chromaOffset", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "dataIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

float glitchPattern(vec2 p, float t) {
  vec2 grid = floor(p * vec2(16.0, 48.0));
  float h = hash12(grid + floor(t * 12.0));
  float pulse = step(0.65, h) * sin(p.y * 30.0 + t * 20.0);
  return pulse;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0);
  
  // Quantized time for digital step feel
  float stepT = floor(tLoop * 16.0) / 16.0;
  float sliceIdx = floor(uv.y * sliceDensity);
  float sliceRnd = hash12(vec2(sliceIdx, stepT));
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.8;
  float shift = (step(0.7, sliceRnd) * (sliceRnd - 0.7) * 0.5) * (1.0 + beat * 2.0);
  
  vec2 shiftedUV = uv;
  shiftedUV.x += shift;
  
  // RGB Split computation
  float ch = chromaOffset * (1.0 + audioHigh * 1.5);
  float rPattern = glitchPattern(shiftedUV + vec2(ch, 0.0), stepT);
  float gPattern = glitchPattern(shiftedUV, stepT);
  float bPattern = glitchPattern(shiftedUV - vec2(ch, 0.0), stepT);
  
  // Background streaming bars
  float scanline = sin(uv.y * 180.0 + tLoop * 10.0) * 0.1;
  float dataStream = step(0.85, hash12(floor(shiftedUV * vec2(40.0, 6.0)) + vec2(0.0, floor(tLoop * 24.0))));
  
  vec3 col = vec3(
    rPattern * 1.2 + dataStream * 0.8,
    gPattern * 0.9 + dataStream * 0.4 + scanline,
    bPattern * 1.5 + dataStream * 1.0
  ) * dataIntensity;
  
  // Vignette & Center focus
  col *= smoothstep(1.5, 0.2, length(uv));
  col = max(col, vec3(0.0));
  
  gl_FragColor = vec4(col, 1.0);
}
