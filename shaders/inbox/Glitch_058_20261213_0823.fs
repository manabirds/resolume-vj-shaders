/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.5, 1.0] }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

float dataBlock(vec2 uv, float t) {
  vec2 g = floor(uv * vec2(streamDensity * 0.5, streamDensity));
  float n = hash(g.x * 127.1 + g.y * 311.7 + floor(t * 8.0));
  return step(0.65, n);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float slice = floor(gl_FragCoord.y * 0.03 + t * 4.0);
  float sliceShift = (hash(slice) - 0.5) * 0.3 * glitchIntensity * step(0.6, hash(slice * 13.7));
  uv.x += sliceShift * (1.0 + beat * 1.5);

  vec2 uvR = uv + vec2(rgbSplit * (1.0 + beat), 0.0);
  vec2 uvB = uv - vec2(rgbSplit * (1.0 + beat), 0.0);

  float bR = dataBlock(uvR, t);
  float bG = dataBlock(uv, t);
  float bB = dataBlock(uvB, t);

  vec3 col = vec3(bR, bG, bB) * 0.8;
  vec3 neon = neonColor.rgb;
  if (hueShift > 0.01) neon = mix(neon, vec3(1.0, 0.0, 0.8), hueShift);

  col += neon * bG * 0.6;
  float scanline = sin(gl_FragCoord.y * 1.5) * 0.15;
  col -= scanline;
  col = col / (1.0 + col * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
