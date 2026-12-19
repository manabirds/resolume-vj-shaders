/*{
  "DESCRIPTION": "[Layer1 / Effect] Live video filter combining kaleidoscopic mirror folding, RGB chromatic split, and beat-reactive scanline glitch.",
  "CREDIT": "VJ Local Generator (Effect)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Effect", "Stylize", "Glitch"],
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uChroma", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uGlitch", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }
  ]
}*/

#define PI 3.14159265359
float hash21(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  float t = TIME * uSpeed;
  float seg = max(1.0, floor(uSegments + 0.5));
  if (seg > 1.5) {
    float a = atan(p.y, p.x) + t * 0.2;
    float r = length(p);
    float sector = 2.0 * PI / seg;
    a = abs(mod(a, sector) - sector * 0.5);
    p = vec2(cos(a), sin(a)) * r;
  }
  vec2 ku = p + 0.5;
  float sl = floor(ku.y * 32.0);
  float tr = step(1.0 - uGlitch * 0.5, hash21(vec2(sl, floor(t * 14.0))));
  ku.x = fract(ku.x + (hash21(vec2(sl, floor(t * 22.0))) - 0.5) * 0.12 * uGlitch * tr);
  float cR = IMG_NORM_PIXEL(inputImage, ku + vec2(uChroma, 0.0)).r;
  float cG = IMG_NORM_PIXEL(inputImage, ku).g;
  float cB = IMG_NORM_PIXEL(inputImage, ku - vec2(uChroma, 0.0)).b;
  gl_FragColor = vec4(cR, cG, cB, 1.0);
}
