/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mirrorFold", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float bassPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.6 + 0.4 * audioBass);

  // Polar coordinate transformation for kaleidoscope
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.25;
  
  // Kaleidoscopic mirror folding
  float sides = floor(kaleidoSides);
  float tau = 6.2831853;
  float seg = tau / sides;
  a = mod(a, seg);
  if (mirrorFold > 0.5) {
    a = abs(a - seg * 0.5);
  }

  // Audio-reactive radial warp
  r = pow(r, 1.0 - zoomWarp * 0.5 * (1.0 + bassPulse));
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  // RGB split sampling
  float split = chromaSplit * (1.0 + bassPulse * 1.5);
  vec2 dir = normalize(kUV - vec2(0.5));
  if (length(dir) < 0.001) dir = vec2(1.0, 0.0);

  vec4 cr = IMG_NORM_PIXEL(inputImage, clamp(kUV + dir * split, 0.0, 1.0));
  vec4 cg = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0));
  vec4 cb = IMG_NORM_PIXEL(inputImage, clamp(kUV - dir * split, 0.0, 1.0));

  vec3 col = vec3(cr.r, cg.g, cb.b);

  // Hue shift post-process
  if (hueShift > 0.01) {
    float angle = hueShift * 6.2831853;
    mat3 rgb2yiq = mat3(0.299, 0.587, 0.114, 0.596, -0.274, -0.322, 0.211, -0.523, 0.312);
    mat3 yiq2rgb = mat3(1.0, 0.956, 0.621, 1.0, -0.272, -0.647, 1.0, -1.106, 1.703);
    vec3 yiq = rgb2yiq * col;
    float h = atan(yiq.z, yiq.y) + angle;
    float len = length(yiq.yz);
    yiq.y = len * cos(h);
    yiq.z = len * sin(h);
    col = yiq2rgb * yiq;
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
