/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Mirror Warp with RGB Beat Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "radialZoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "mirrorMix", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + 0.6 * audioBass);

  float r = length(uv) * radialZoom * (1.0 - beat * 0.2);
  float phi = atan(uv.y, uv.x) + ang * 0.2;
  float slice = 6.2831853 / floor(kaleidoSlices);
  phi = abs(mod(phi, slice) - 0.5 * slice);

  vec2 foldedUV = vec2(cos(phi), sin(phi)) * r;
  vec2 kaleidoTex = foldedUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  vec2 targetUV = mix(normUV, kaleidoTex, mirrorMix);

  float split = chromaSplit * (1.0 + beat * 2.0);
  vec2 dir = normalize(targetUV - 0.5 + 0.0001);
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(targetUV + dir * split, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(targetUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(targetUV - dir * split, 0.0, 1.0));

  vec3 finalCol = vec3(colR.r, colG.g, colB.b);
  float scanline = sin(gl_FragCoord.y * 1.5 + ang * 10.0) * 0.06 * (1.0 + beat);
  finalCol += scanline;
  finalCol *= (1.0 + beat * 0.35) * glowIntensity;

  gl_FragColor = vec4(finalCol, 1.0);
}
