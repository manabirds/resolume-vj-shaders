/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "foldSymmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "radialWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 st = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Kaleidoscopic polar mapping
  float r = length(uv);
  float a = atan(uv.y, uv.x) + loopT * 0.25;
  float sector = 6.2831853 / foldSymmetry;
  a = mod(a, sector) - sector * 0.5;
  a = abs(a);
  
  // Radial liquid audio distortion
  r += sin(r * 12.0 - loopT * 2.0) * (radialWarp * 0.08) * (1.0 + beat);
  vec2 mappedP = vec2(cos(a), sin(a)) * r;
  vec2 targetUV = mappedP * 0.65 + 0.5;
  
  // Chromatic split sampling
  vec2 dir = normalize(uv + 0.0001);
  float split = rgbSplit * (1.0 + beat * 1.5 + audioHigh * 0.8);
  
  vec4 cr = IMG_NORM_PIXEL(inputImage, clamp(targetUV + dir * split, 0.0, 1.0));
  vec4 cg = IMG_NORM_PIXEL(inputImage, clamp(targetUV, 0.0, 1.0));
  vec4 cb = IMG_NORM_PIXEL(inputImage, clamp(targetUV - dir * split, 0.0, 1.0));
  
  vec3 col = vec3(cr.r, cg.g, cb.b);
  
  // Audio reactive edge pulse
  col += vec3(beat * 0.2) * (1.0 - smoothstep(0.0, 0.7, r));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
