/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 screenUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(p);
  float a = atan(p.y, p.x);

  float seg = floor(kaleidoSegments);
  float segAngle = 6.2831853 / seg;
  a = mod(a, segAngle);
  a = abs(a - 0.5 * segAngle);

  p = vec2(cos(a), sin(a)) * r;
  p *= 1.0 + sin(r * 8.0 - t * 2.0) * radialWarp * 0.15 * (1.0 + beat);

  vec2 finalUV = p * 0.5 + 0.5;
  float glitchLine = step(0.92, sin(finalUV.y * 120.0 + t * 8.0)) * scanlineGlitch * (0.02 + beat * 0.03);
  finalUV.x += glitchLine;

  float split = chromaSplit * (1.0 + beat * 0.8);
  vec2 dir = normalize(p + vec2(0.001));

  float rCol = IMG_NORM_PIXEL(inputImage, clamp(finalUV + dir * split, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(finalUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(finalUV - dir * split, 0.0, 1.0)).b;

  vec3 col = vec3(rCol, gCol, bCol);
  col = col / (1.0 + col * 0.15);

  gl_FragColor = vec4(col, 1.0);
}
