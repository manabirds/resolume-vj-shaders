/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[FF_EFFECT] Kaleidoscopic RGB Aberration Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uAberration", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = texUV - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.25;

  float r = length(p) / (uZoom + bass);
  float a = atan(p.y, p.x) + t * 0.2;
  float seg = 6.2831853 / uSegments;
  a = abs(mod(a, seg) - seg * 0.5);

  vec2 kaleidoUV = vec2(cos(a), sin(a)) * r + 0.5;
  float ca = uAberration * (1.0 + bass * 2.0);
  vec2 dir = normalize(kaleidoUV - 0.5 + 1e-4);

  float cr = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV + dir * ca, 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV - dir * ca, 0.0, 1.0)).b;

  vec3 col = vec3(cr, cg, cb);
  gl_FragColor = vec4(col, 1.0);
}
