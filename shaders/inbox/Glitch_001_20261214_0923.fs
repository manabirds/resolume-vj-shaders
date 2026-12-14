/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "shiftAmount", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "sliceDisplace", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0);
  float tRad = tLoop * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Horizontal slice glitch displacement
  float sliceId = floor(uv.y * 12.0);
  float sliceRand = sin(sliceId * 78.233 + sin(tRad * 3.0));
  float shiftX = step(0.75, abs(sliceRand)) * sign(sliceRand) * sliceDisplace * (1.0 + beat);
  vec2 p = uv + vec2(shiftX, 0.0);
  
  // Neon vertical data streams
  float colId = floor(p.x * streamDensity);
  float colRand = fract(sin(colId * 43.123) * 43758.5453);
  float flowY = fract(p.y - tLoop * (1.2 + colRand * 1.5));
  float stream = smoothstep(0.9, 0.99, flowY) * step(0.3, colRand);
  
  // Dynamic RGB Chromatic Split
  float split = shiftAmount * (1.0 + beat * 1.5);
  float rChan = stream * (sin((p.x + split) * streamDensity * 3.14159) * 0.5 + 0.5);
  float gChan = stream * (sin(p.x * streamDensity * 3.14159) * 0.5 + 0.5);
  float bChan = stream * (sin((p.x - split) * streamDensity * 3.14159) * 0.5 + 0.5);
  
  vec3 col = vec3(rChan, gChan, bChan) * primaryColor.rgb * 1.8;
  
  // Horizontal laser scan flashes
  float scanLine = smoothstep(0.02, 0.0, abs(fract(p.y * 3.0 - tLoop * 0.5) - 0.5));
  col += accentColor.rgb * scanLine * (0.4 + beat * 0.6);
  
  if (hueShift > 0.001) {
    col = hsv2rgb(fract(vec3(hueShift + p.y * 0.2, 0.8, max(col.r, max(col.g, col.b)))));
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
