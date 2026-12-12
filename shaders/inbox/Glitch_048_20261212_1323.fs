/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB Shift & Neon Cyber Data-Stream Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "rgbShift", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "dataStreamSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * 0.1031);
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.x + p3.y) * p3.z);
}

vec3 renderCyberStream(vec2 uv, float tLoop, float offset) {
  vec2 suv = uv + vec2(offset, 0.0);
  float rowId = floor(suv.y * sliceDensity);
  float rowRnd = hash12(vec2(rowId, floor(tLoop * 4.0)));
  
  // Horizontal slice jitter
  float sliceDisplace = (rowRnd - 0.5) * step(0.65, rowRnd) * 0.25;
  suv.x += sliceDisplace;

  // Flowing matrix-like pulse stream
  float colId = floor(suv.x * 32.0);
  float stream = fract(hash12(vec2(colId, 17.1)) * 10.0 + suv.y * 3.0 + tLoop * dataStreamSpeed);
  float charBlock = step(0.6, stream) * step(0.2, fract(suv.y * sliceDensity));
  
  // Diagonal scanbeam
  float beam = smoothstep(0.04, 0.0, abs(fract(suv.y * 0.7 - suv.x * 0.3 + tLoop * 0.5) - 0.5));
  float intensity = charBlock * 0.8 + beam * 0.6;
  
  vec3 col = vec3(intensity);
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.5 + 0.5 * audioBass);
  float shift = rgbShift * (1.0 + beat * 0.8);

  // Chromatic RGB displacement split
  float r = renderCyberStream(uv, tLoop,  shift).r;
  float g = renderCyberStream(uv, tLoop,  0.0).g;
  float b = renderCyberStream(uv, tLoop, -shift).b;

  vec3 col = vec3(r * 1.2, g * 0.7 + r * 0.2, b * 1.4 + g * 0.3);
  col *= (1.0 + 0.4 * sin(uv.y * 300.0 + tLoop * 10.0)); // CRT Scanline
  
  // Hue rotation
  float angle = hueShift * 6.2831853;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  col.rg = rot * col.rg;
  col = abs(col) * glowIntensity;

  // Controlled strobe flash trigger
  col += vec3(0.5) * strobe * step(0.92, fract(TIME * 6.0));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
