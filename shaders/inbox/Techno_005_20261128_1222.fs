/*{
  "ISFVSN": "2.0",
  "CREDIT": "VJ Industrial Series",
  "DESCRIPTION": "Brutalist hydraulic grid and architectural laser frame for Layer 3 overlays",
  "CATEGORIES": ["Generator", "Geometry"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "gridDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0},
    {"NAME": "aperture", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.1, "MAX": 0.85},
    {"NAME": "lineSharpness", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0},
    {"NAME": "accentMix", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0}
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float sharp = mix(0.018, 0.002, lineSharpness);

  float centerDist = length(uv);
  float frameMask = smoothstep(aperture - 0.06, aperture + 0.06, max(abs(uv.x), abs(uv.y)));

  float piston = 0.03 * sin(t * 1.5) * (0.5 + pulse);
  vec2 p = abs(uv);
  float outerFrame = abs(sdBox(p, vec2(0.76 - piston, 0.44 - piston * 0.5)));
  float innerFrame = abs(sdBox(p, vec2(aperture + 0.06, aperture * 0.72 + 0.04)));

  float frameLine = smoothstep(sharp * 1.4, 0.0, outerFrame) + smoothstep(sharp, 0.0, innerFrame) * 0.85;

  vec2 gp = uv * gridDensity;
  gp.y += t * 0.35 * sign(uv.y);
  gp.x += sin(floor(gp.y) + t * 0.8) * 0.15 * pulse;
  vec2 cell = abs(fract(gp) - 0.5);
  float gridLines = smoothstep(sharp * gridDensity * 1.2, 0.0, min(cell.x, cell.y));

  vec2 rp = uv * rot(0.785398);
  float diagRail = smoothstep(sharp * 1.5, 0.0, abs(abs(rp.x) - (aperture * 0.95 + 0.12 * cos(t * 0.7))));
  float tickWave = smoothstep(0.92, 0.99, sin(rp.y * 24.0 - t * 2.5));
  float struts = diagRail * (0.35 + 0.65 * tickWave);

  float waveY = 0.025 * (0.3 + pulse) * sin(uv.x * 18.0 + t * 2.0) * cos(uv.x * 7.0 - t);
  float oscLine = smoothstep(sharp * 1.3, 0.0, abs(abs(uv.y) - (aperture * 0.82 + waveY))) * step(abs(uv.x), 0.72);

  float monoStructure = (gridLines * 0.35 + frameLine + struts * 0.8) * frameMask;
  float accentSignal = (oscLine + smoothstep(sharp * 2.0, 0.0, outerFrame) * (0.4 + 0.6 * pulse)) * frameMask;

  vec3 accentCol = hsv2rgb(vec3(fract(hueShift), 0.9, 1.0));
  vec3 baseWhite = vec3(0.95, 0.97, 1.0);
  vec3 col = baseWhite * monoStructure + mix(baseWhite, accentCol, accentMix) * accentSignal;
  col = clamp(col, 0.0, 1.0);

  float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(col, luma);
}
