/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "rgbOffset", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "dataColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hash1(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.5;
  
  // Stepped block displacement along Y
  float blockY = floor(uv.y * 12.0);
  float shiftH = sin(blockY * 4.2 + loopT * 2.0) * cos(blockY * 1.5);
  float glitchMask = step(0.65, fract(sin(blockY + floor(TIME * speed * 4.0)) * 437.58)) * glitchIntensity;
  
  vec2 shiftedUV = uv;
  shiftedUV.x += shiftH * glitchMask * 0.15 * (1.0 + beat);
  
  // Cyber Matrix Rain / Data Stream columns
  vec2 streamCoord = vec2(floor(shiftedUV.x * streamDensity), shiftedUV.y);
  float streamSpeed = (hash1(vec2(streamCoord.x, 3.0)) * 0.5 + 0.5) * 6.2831853;
  float charDrop = fract(shiftedUV.y * 8.0 - loopT * 2.0 - streamSpeed);
  float streamVal = smoothstep(0.9, 0.0, charDrop) * step(0.3, hash1(vec2(streamCoord.x, floor(shiftedUV.y * 24.0))));
  
  // RGB Chromatic Split
  float off = rgbOffset * (1.0 + glitchMask + beat * 0.5);
  float patR = sin((shiftedUV.x + off) * 40.0 + loopT) * sin(shiftedUV.y * 30.0);
  float patG = sin(shiftedUV.x * 40.0 + loopT) * sin(shiftedUV.y * 30.0);
  float patB = sin((shiftedUV.x - off) * 40.0 + loopT) * sin(shiftedUV.y * 30.0);
  
  vec3 tint = hsv2rgb(vec3(fract(hueShift + 0.45), 0.85, 1.0)) * dataColor.rgb;
  
  vec3 col = vec3(patR, patG, patB) * 0.5 + vec3(0.5);
  col += tint * (streamVal * 1.5);
  
  // Scanline overlay
  float scanline = sin(gl_FragCoord.y * 1.2) * 0.15;
  col -= scanline;
  
  // Contrast and dark core background
  col = pow(max(col, 0.0), vec3(1.6)) * 1.4;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
