/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);

  float r = length(p);
  float a = atan(p.y, p.x);
  float seg = 6.2831853 / floor(kaleidoSegments);
  a = abs(mod(a + loopT * 0.2, seg) - seg * 0.5);
  vec2 kP = vec2(cos(a), sin(a)) * r * (1.0 - zoomPulse * beat * 0.3);

  vec2 targetUV = kP;
  targetUV.x /= (RENDERSIZE.x / RENDERSIZE.y);
  targetUV += 0.5;

  float slice = step(0.92, sin(targetUV.y * 40.0 + loopT * 4.0));
  targetUV.x += slice * glitchIntensity * 0.06 * sin(loopT * 8.0);

  float disp = chromaSplit * (1.0 + beat * 1.5);
  vec2 dir = normalize(kP + 0.0001);

  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(targetUV + dir * disp, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(targetUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(targetUV - dir * disp, 0.0, 1.0));

  vec3 finalRGB = vec3(colR.r, colG.g, colB.b);
  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(finalRGB);
    hsv.x = fract(hsv.x + hueShift);
    finalRGB = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(finalRGB, 1.0);
}
