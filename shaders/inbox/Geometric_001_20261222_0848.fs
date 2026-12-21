/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Sacred Geometric Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 0.95, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.95, 0.35, 0.8, 1.0] }
  ]
}*/
#define PI 3.14159265359
#define TWO_PI 6.28318530718

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 c1, vec3 c2) {
  return mix(c1, c2, 0.5 + 0.5 * cos(TWO_PI * (t + hueShift)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  vec2 tCirc = vec2(cos(loopT), sin(loopT));

  float r = length(uv) + 0.0001;
  float a = atan(uv.y, uv.x);

  // Kaleidoscopic fold
  float seg = TWO_PI / symmetry;
  a = abs(mod(a + loopT * 0.25, seg) - 0.5 * seg);
  vec2 p = vec2(cos(a), sin(a)) * r;

  // Audio react
  float beatPulse = pow(0.5 + 0.5 * cos(phase * TWO_PI), 4.0) * 0.15;
  float bassReact = audioBass * 0.25;

  vec3 col = vec3(0.015, 0.01, 0.025);
  float depth = 1.0 / (r + 0.08);

  for (int i = 1; i <= 8; i++) {
    if (float(i) > complexity) break;
    float fi = float(i);
    vec2 q = p * rot(fi * 0.4 + tCirc.x * 0.3);
    float poly = abs(max(abs(q.x) * 0.866025 + q.y * 0.5, abs(q.y)) - (fi * 0.045 + beatPulse));
    float ring = abs(r - (fi * 0.05 + 0.02 * sin(loopT + fi)));
    float d = min(poly, ring);
    float glow = (0.0018 + bassReact * 0.001) / (d + 0.0008);
    vec3 c = palette(fi * 0.12 + depth * 0.05, primaryColor.rgb, secondaryColor.rgb);
    col += c * glow * glowIntensity;
  }

  // Soft vignette
  col *= smoothstep(1.3, 0.2, r);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
