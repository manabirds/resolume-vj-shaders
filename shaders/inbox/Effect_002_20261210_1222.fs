/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio-reactive kaleidoscopic RGB prism glitch filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "kaleidoMix", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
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
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float bass = audioBass * 0.6 + beat * 0.4;

  // Audio-reactive dynamic zoom
  float currentZoom = 1.0 + zoomPulse * (bass * 0.45 + sin(t * 1.5) * 0.1);
  p /= currentZoom;

  // Kaleidoscopic mirror symmetry
  float r = length(p);
  float a = atan(p.y, p.x) + t * 0.2;
  float n = floor(slices);
  float segment = 6.2831853 / n;
  a = abs(mod(a, segment) - 0.5 * segment);
  vec2 p_kaleido = vec2(cos(a), sin(a)) * r;
  p_kaleido.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 uv_kaleido = p_kaleido + 0.5;

  vec2 targetUV = mix(uv, uv_kaleido, kaleidoMix);

  // Glitch scanline displacement
  float glitchLine = step(0.92, sin(targetUV.y * 50.0 + t * 12.0 + audioHigh * 5.0));
  float glitchShift = (sin(targetUV.y * 120.0 + t * 25.0) * glitchIntensity * 0.05 + glitchLine * 0.04) * (audioMed * 0.7 + 0.3);
  targetUV.x += glitchShift;

  // RGB Chromatic Aberration Prism
  vec2 dir = normalize(targetUV - 0.5 + 0.0001);
  float dist = length(targetUV - 0.5);
  float split = chromaSplit * (1.0 + bass * 1.5) * (0.5 + dist * 1.2);

  vec2 uvR = targetUV + dir * split;
  vec2 uvG = targetUV;
  vec2 uvB = targetUV - dir * split;

  float colR = IMG_NORM_PIXEL(inputImage, clamp(uvR, 0.0, 1.0)).r;
  float colG = IMG_NORM_PIXEL(inputImage, clamp(uvG, 0.0, 1.0)).g;
  float colB = IMG_NORM_PIXEL(inputImage, clamp(uvB, 0.0, 1.0)).b;
  vec3 col = vec3(colR, colG, colB);

  // Hue shift and tint overlay
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift + t * 0.05 + bass * 0.1);
  hsv.y = clamp(hsv.y * (1.1 + bass * 0.3), 0.0, 1.0);
  col = hsv2rgb(hsv);

  col = mix(col, col * tintColor.rgb * 1.5, tintColor.a * 0.3);

  // Subtle edge vignette
  col *= smoothstep(1.2, 0.3, length(uv - 0.5));

  gl_FragColor = vec4(col, 1.0);
}