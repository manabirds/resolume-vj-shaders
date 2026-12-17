/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDisplace", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uStreamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uChromatic", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) { return fract(sin(p * 127.1) * 43758.5453); }

float samplePattern(vec2 uv, float t) {
  float slice = floor(uv.y * 18.0);
  float shift = (hash11(slice + floor(t * 8.0)) - 0.5) * 2.0;
  uv.x += shift * 0.08;
  float stream = sin(uv.x * 32.0 + t * 4.0) * sin(uv.y * uStreamDensity - t * 6.0);
  float block = step(0.65, fract(uv.x * 8.0 + hash11(slice) * 4.0));
  return clamp(stream * block * 1.8, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float sliceId = floor((uv.y + 1.0) * 12.0);
  float sliceGlitch = sin(sliceId * 33.1 + t * 4.0);
  float disp = step(0.75, sliceGlitch) * (sin(sliceId * 15.0) * uDisplace);
  uv.x += disp;

  float beatPulse = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.1;
  float chrom = uChromatic + beatPulse;

  float r = samplePattern(uv + vec2(chrom, 0.0), t);
  float g = samplePattern(uv, t);
  float b = samplePattern(uv - vec2(chrom, 0.0), t);

  vec3 col = vec3(r, g * 0.9, b * 1.2);
  col += vec3(0.05, 0.02, 0.1); // Deep ambient background
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
