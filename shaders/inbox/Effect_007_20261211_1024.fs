/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "mirrorMix", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texCoord = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatHop = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(p);
  float a = atan(p.y, p.x) + tLoop * rotationSpeed;

  float n = segments;
  float sector = 6.2831853 / n;
  float foldedA = abs(mod(a, sector) - sector * 0.5);
  vec2 kaleidoP = vec2(cos(foldedA), sin(foldedA)) * r;

  float zoom = 1.0 + beatHop * zoomPulse + 0.1 * sin(tLoop);
  vec2 processedCoord = kaleidoP * zoom + 0.5;
  vec2 finalUV = mix(texCoord, processedCoord, mirrorMix);

  vec2 splitOffset = vec2(chromaSplit * (1.0 + beatHop * 1.5), 0.0);
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(finalUV + splitOffset, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(finalUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(finalUV - splitOffset, 0.0, 1.0)).b;

  vec3 col = vec3(rChan, gChan, bChan);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
