/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoK", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchSlice", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = uv - 0.5;
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Audio-reactive zoom and warp
  float zoom = 1.0 - (zoomWarp * 0.25 * beatPulse) + 0.08 * sin(timeAng);
  centered *= zoom;

  // Kaleidoscopic mirror folding
  if (kaleidoK >= 2.0) {
    float seg = 6.2831853 / floor(kaleidoK);
    float ang = atan(centered.y, centered.x);
    ang = mod(ang, seg);
    ang = abs(ang - seg * 0.5);
    centered = length(centered) * vec2(cos(ang), sin(ang));
  }

  // Horizontal Glitch Displacements
  float scanline = sin(uv.y * 80.0 + timeAng * 4.0);
  float glitch = step(0.92, sin(uv.y * 12.0 + timeAng * 2.0)) * (sin(uv.y * 300.0) * glitchSlice * 0.05);
  glitch *= (1.0 + audioHigh * 1.5);
  centered.x += glitch;

  vec2 warpUV = centered + 0.5;

  // Chromatic RGB Aberration Dispersion Split
  float split = (rgbSplit + beatPulse * 0.04);
  vec2 dir = normalize(centered + vec2(0.001));

  vec2 uvR = clamp(warpUV + dir * split, 0.0, 1.0);
  vec2 uvG = clamp(warpUV, 0.0, 1.0);
  vec2 uvB = clamp(warpUV - dir * split, 0.0, 1.0);

  float r = IMG_NORM_PIXEL(inputImage, uvR).r;
  float g = IMG_NORM_PIXEL(inputImage, uvG).g;
  float b = IMG_NORM_PIXEL(inputImage, uvB).b;

  vec3 col = vec3(r, g, b);

  // Hue shift adjustment
  if (abs(hueShift) > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
