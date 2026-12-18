/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 }
  ]
}*/
void main() {
  vec2 st = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.0);

  float r = length(centered);
  float a = atan(centered.y, centered.x) + t * 0.2;
  float tau = 6.2831853;
  float sector = tau / floor(segments + 0.5);
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);

  vec2 kUv = vec2(cos(a), sin(a)) * r;
  kUv *= 1.0 - (zoomPulse * (0.3 + 0.7 * bass));
  vec2 baseUv = kUv + 0.5;

  float scanline = sin(st.y * 120.0 + t * 8.0);
  float gGlitch = step(0.96 - glitchAmount * 0.15, sin(st.y * 30.0 + t * 5.0)) * glitchAmount;
  baseUv.x += gGlitch * 0.05 * sin(t * 15.0);

  float split = chromaSplit * (1.0 + bass * 0.8);
  vec2 dir = normalize(centered + vec2(0.001));

  float cr = IMG_NORM_PIXEL(inputImage, clamp(baseUv + dir * split, 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(baseUv, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(baseUv - dir * split, 0.0, 1.0)).b;

  vec3 col = vec3(cr, cg, cb);
  col += vec3(scanline * 0.04);
  col = mix(col, col.gbr, hueShift);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
