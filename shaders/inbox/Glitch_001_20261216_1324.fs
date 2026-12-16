/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchFrequency", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rgbSplitWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float rand1D(float n) {
  return fract(sin(n) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float bass = (audioBass > 0.001) ? audioBass : pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float sliceBand = floor(uv.y * 14.0 * glitchFrequency);
  float sliceShift = sin(sliceBand * 2.5 + tCirc.x * 6.0) * step(0.65, sin(sliceBand * 12.0 + tCirc.y * 4.0)) * rgbSplitWidth * (1.0 + bass * 2.0);
  
  vec2 p = uv;
  p.x += sliceShift;
  
  float streamY = fract(p.y * streamDensity + loopTime * 3.0);
  float streamBar = step(0.75, streamY) * step(abs(fract(p.x * 8.0 + sliceBand) - 0.5), 0.35);
  
  float rChan = streamBar * step(0.0, p.x + rgbSplitWidth);
  float gChan = streamBar;
  float bChan = streamBar * step(0.0, -p.x + rgbSplitWidth);
  
  vec3 glitchCol = vec3(rChan, gChan, bChan);
  vec3 neon = hsv2rgb(vec3(fract(0.45 + hueShift), 0.85, 1.0)) * streamColor.rgb;
  vec3 col = glitchCol * neon * (0.9 + bass * 1.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
