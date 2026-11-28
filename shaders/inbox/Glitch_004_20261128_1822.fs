/*{
  "DESCRIPTION": "Controlled digital glitch bars, CRT scanlines, and chromatic data streams for Layer 3 overlay.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Glitch", "Overlay", "Generator"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "glitchDensity", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "scanlineMix", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "frameMask", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0}
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

vec3 hueRotate(vec3 col, float h) {
  vec3 k = vec3(0.57735);
  float a = h * 6.2831853;
  float c = cos(a);
  float s = sin(a);
  return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

float dataStream(vec2 uv, float t, float dens, float seed) {
  vec2 grid = vec2(24.0, 48.0);
  vec2 cell = floor(uv * grid);
  vec2 f = fract(uv * grid);
  float rowSpeed = (hash21(vec2(cell.y, seed)) - 0.5) * 2.5;
  float shiftedX = floor(uv.x * grid.x + t * rowSpeed);
  float n1 = hash21(vec2(shiftedX, cell.y + floor(t * 0.5)));
  float n2 = hash21(vec2(shiftedX, cell.y + floor(t * 0.5) + 1.0));
  float n = mix(n1, n2, smoothstep(0.0, 1.0, fract(t * 0.5)));
  float thresh = mix(0.95, 0.55, dens);
  float cellOn = smoothstep(thresh, thresh + 0.08, n);
  float box = smoothstep(0.08, 0.16, f.x) * smoothstep(0.92, 0.84, f.x);
  box *= smoothstep(0.18, 0.28, f.y) * smoothstep(0.82, 0.72, f.y);
  return cellOn * box;
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;

  float radial = length(p);
  float centerClear = smoothstep(0.18, 0.62, radial);
  float edgeFade = smoothstep(0.95, 0.35, radial);
  float frame = mix(1.0, centerClear * edgeFade * 1.35, frameMask);

  float bandY = floor(uv.y * 18.0);
  float wave = 0.5 + 0.5 * sin(t * 1.4 + bandY * 0.75);
  float barMask = smoothstep(0.72 - glitchDensity * 0.35, 0.92, wave);
  float barHeight = smoothstep(0.05, 0.25, fract(uv.y * 18.0)) * smoothstep(0.95, 0.75, fract(uv.y * 18.0));

  float split = (0.008 + 0.028 * chromaSplit) * (0.4 + 0.6 * pulse);
  float rStream = dataStream(uv + vec2(split, 0.0), t, glitchDensity, 1.0);
  float gStream = dataStream(uv, t, glitchDensity, 1.0);
  float bStream = dataStream(uv - vec2(split, 0.0), t, glitchDensity, 1.0);

  float blockBand = dataStream(uv * vec2(0.45, 0.35) + vec2(0.0, t * 0.08), t * 0.6, glitchDensity * 0.9, 7.0);
  vec3 streamCol = vec3(rStream, gStream, bStream);
  vec3 barCol = vec3(0.15, 0.85, 1.0) * barMask * barHeight * (0.35 + 0.65 * pulse);
  vec3 blockCol = vec3(1.0, 0.28, 0.72) * blockBand * (0.4 + 0.6 * pulse);

  float crtLine = 0.5 + 0.5 * sin(gl_FragCoord.y * 1.6 - t * 2.2);
  float scanEnv = mix(1.0, 0.35 + 0.65 * crtLine, scanlineMix);

  vec3 col = (streamCol * 0.95 + barCol * 0.85 + blockCol * 0.75) * scanEnv;
  col *= frame * (0.65 + 0.55 * pulse);
  col = hueRotate(col, hueShift);
  col = clamp(col, 0.0, 1.0);

  float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(col, luma);
}