/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Mirror & Chromatic Aberration Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "bassZoom", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "refractIntensity", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic polar folding
  float r = length(uv);
  float a = atan(uv.y, uv.x) + sin(tLoop) * 0.4;
  float slice = 6.2831853 / kaleidoSlices;
  a = abs(mod(a, slice) - slice * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r;

  // Bass radial shockwave zoom & ripple
  float shock = sin(r * 22.0 - tLoop * 4.0) * refractIntensity * (1.0 + beat * 1.5);
  kUV *= (1.0 - bassZoom * beat);
  kUV += normalize(kUV + 0.001) * shock;

  // Re-map back to normalized 0.0 .. 1.0 texture coordinates
  vec2 baseTex = kUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  float shift = chromaSplit * (1.0 + beat * 2.0);

  // Sample RGB channels with chromatic aberration
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(baseTex + vec2(shift, 0.0), 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(baseTex, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(baseTex - vec2(shift, 0.0), 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  // Optional hue rotation
  float hAngle = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hAngle), -sin(hAngle), sin(hAngle), cos(hAngle));
  col.rg = rot * col.rg;
  col = abs(col);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
