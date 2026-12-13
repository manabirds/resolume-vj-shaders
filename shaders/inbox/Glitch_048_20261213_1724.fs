/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber Data Stream RGB Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "chromaOffset", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.7, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float dataField(vec2 p, float loopTime, float beat) {
  float colIndex = floor(p.x * streamDensity);
  float colRand = sin(colIndex * 123.456 + floor(loopTime * 8.0));
  float yPos = p.y + loopTime * (1.5 + colRand * 0.8);
  float cellY = fract(yPos * 8.0);
  float dataBit = step(0.65, fract(colRand * 43.12 + cellY));
  float beamDist = abs(fract(p.x * streamDensity) - 0.5);
  return (0.01 / (beamDist + 0.02)) * dataBit * (1.0 + beat * 0.7);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  float sliceLine = floor(uv.y * sliceFrequency);
  float sliceRand = sin(sliceLine * 54.321 + loopTime * 4.0);
  float glitchSlice = step(0.75, fract(sliceRand * 13.0 + beat * 0.5)) * sin(loopTime * 8.0 + sliceLine) * 0.08;
  vec2 p = uv + vec2(glitchSlice, 0.0);

  float split = chromaOffset * (1.0 + beat * 0.5);
  float redVal = dataField(p + vec2(split, 0.0), loopTime, beat);
  float grnVal = dataField(p, loopTime, beat);
  float bluVal = dataField(p - vec2(split, 0.0), loopTime, beat);

  vec3 neon = streamColor.rgb;
  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(neon);
    neon = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  vec3 col = vec3(redVal, grnVal, bluVal) * neon * 1.5;
  col *= glowIntensity;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
