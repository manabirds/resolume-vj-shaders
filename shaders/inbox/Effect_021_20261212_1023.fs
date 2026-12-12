/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "audioZoom", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 kaleido(vec2 uv, float n) {
  float angle = 3.14159265 / n;
  float a = atan(uv.y, uv.x) + angle;
  float r = length(uv);
  a = mod(a, 2.0 * angle);
  a = abs(a - angle);
  return vec2(cos(a), sin(a)) * r;
}

void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (audioBass * 0.8 + 0.2);

  float zoom = 1.0 - beat * audioZoom;
  vec2 kUV = uv * zoom;
  float rot = sin(loopT) * 0.35 + loopT * 0.2;
  float s = sin(rot), c = cos(rot);
  kUV = vec2(c * kUV.x - s * kUV.y, s * kUV.x + c * kUV.y);
  kUV = kaleido(kUV, max(1.0, floor(kaleidoSlices)));

  float scanlineGlitch = step(0.92, fract(kUV.y * 18.0 + loopT * 4.0 + phase)) * glitchIntensity;
  kUV.x += sin(kUV.y * 60.0 + loopT * 12.0) * (0.015 * scanlineGlitch);

  vec2 outUV = kUV + 0.5;
  float split = chromaSplit * (1.0 + beat * 1.5);
  vec2 redUV   = clamp(outUV + vec2(split, 0.0), 0.0, 1.0);
  vec2 greenUV = clamp(outUV, 0.0, 1.0);
  vec2 blueUV  = clamp(outUV - vec2(split, 0.0), 0.0, 1.0);

  float r = IMG_NORM_PIXEL(inputImage, redUV).r;
  float g = IMG_NORM_PIXEL(inputImage, greenUV).g;
  float b = IMG_NORM_PIXEL(inputImage, blueUV).b;
  vec3 col = vec3(r, g, b);

  if (hueShift > 0.001) {
    float hAngle = hueShift * 6.2831853;
    mat3 rgb2yiq = mat3(0.299, 0.587, 0.114, 0.596, -0.274, -0.322, 0.211, -0.523, 0.312);
    mat3 yiq2rgb = mat3(1.0, 0.956, 0.621, 1.0, -0.272, -0.647, 1.0, -1.106, 1.703);
    vec3 yiq = rgb2yiq * col;
    float h = atan(yiq.z, yiq.y) + hAngle;
    float len = length(yiq.yz);
    yiq.yz = vec2(cos(h), sin(h)) * len;
    col = yiq2rgb * yiq;
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
