/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] }
  ]
}*/
float hash1(float n) { return fract(sin(n) * 43758.5453123); }

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float streamPattern(vec2 uv, float t) {
  vec2 g = vec2(floor(uv.x * 20.0), floor(uv.y * 40.0));
  float rnd = hash1(g.x * 37.1 + g.y * 91.7);
  float fall = fract(uv.y * 2.0 + t * (1.0 + rnd * 2.0));
  return step(0.65, fall) * step(0.4, rnd);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  // Discrete Displaced Slice Glitch
  float sliceId = floor(uv.y * sliceDensity);
  float sliceHash = hash1(sliceId + floor(loopProgress * 32.0));
  float shiftX = (sliceHash - 0.5) * glitchIntensity * 0.3 * (step(0.7, sliceHash) + beat * 0.5);
  vec2 shiftedUV = uv + vec2(shiftX, 0.0);

  // RGB Split Channels
  float split = rgbSplit * (1.0 + beat);
  float pR = streamPattern(shiftedUV + vec2(split, 0.0), loopAng);
  float pG = streamPattern(shiftedUV, loopAng);
  float pB = streamPattern(shiftedUV - vec2(split, 0.0), loopAng);

  // Background Cyber Grid Bars
  float bar = sin(shiftedUV.y * sliceDensity * 0.5 + loopAng * 4.0);
  float grid = step(0.9, sin(shiftedUV.x * 30.0)) * step(0.9, sin(shiftedUV.y * 30.0));

  vec3 col = vec3(pR, pG, pB) * 0.9;
  col += vec3(bar * 0.2, bar * 0.3, bar * 0.5) * 0.4;
  col += accentColor.rgb * grid * 0.6;

  // Scanline darkener
  col *= (0.8 + 0.2 * sin(gl_FragCoord.y * 1.5));
  gl_FragColor = vec4(col, 1.0);
}
