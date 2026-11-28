/*{
  "DESCRIPTION": "Cyberpunk neon laser horizon grid with futuristic HUD hologram rings and telemetry scanner.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Cyberpunk"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "gridDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0},
    {"NAME": "hudRings", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "scanSweep", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "depthWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "brightness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5}
  ]
}*/

#define PI 3.14159265
#define TAU 6.28318530

vec3 cyberPalette(float t, float shift) {
  vec3 a = vec3(0.45, 0.50, 0.55);
  vec3 b = vec3(0.45, 0.42, 0.45);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.55, 0.15, 0.80) + shift;
  return a + b * cos(TAU * (c * t + d));
}

float gridLine(vec2 p, float w) {
  vec2 g = abs(fract(p - 0.5) - 0.5) / w;
  float line = 1.0 - min(min(g.x, g.y), 1.0);
  return smoothstep(0.0, 1.0, line);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float beat = 0.5 + 0.5 * sin(t * 2.2);
  float pulseMod = 1.0 + 0.18 * pulse * beat;

  vec2 cam = vec2(sin(t * 0.35) * 0.08, cos(t * 0.25) * 0.04) * depthWarp;
  vec2 p = uv + cam;

  vec3 col = vec3(0.012, 0.018, 0.042);
  vec3 cPrimary = cyberPalette(0.12, hueShift);
  vec3 cAccent = cyberPalette(0.62, hueShift);

  float ay = abs(p.y);
  float warp = 0.06 * depthWarp * sin(p.x * 2.4 + t * 0.6);
  float z = 1.0 / (ay + 0.11 + warp);
  float scale = 2.2 + gridDensity * 4.8;
  vec2 gCoord = vec2(p.x * z * scale, z * (scale * 0.65) - t * 2.2);

  float g = gridLine(gCoord, 0.045 + 0.015 * z * 0.15);
  float horizonMask = smoothstep(0.01, 0.22, ay);
  float fog = exp(-0.16 * z);
  vec3 gridCol = mix(cPrimary, cAccent, clamp(z * 0.12, 0.0, 1.0));
  col += gridCol * g * horizonMask * fog * (0.85 + 0.35 * pulse * beat);

  float horizonGlow = exp(-ay * 18.0) * (0.45 + 0.25 * pulse * beat);
  col += mix(cPrimary, cAccent, 0.5 + 0.5 * sin(p.x * 2.0 - t)) * horizonGlow;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float hudGlow = 0.0;
  float ringAcc = 0.0;
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float rad = (0.18 + fi * 0.13) * (1.0 + 0.035 * pulse * sin(t * 1.8 - fi));
    float dir = (i == 1) ? -1.0 : 1.0;
    float segFreq = 4.0 + fi * 4.0;
    float seg = smoothstep(-0.15, 0.25, sin(a * segFreq + t * (0.7 + fi * 0.25) * dir));
    float ring = exp(-abs(r - rad) * 140.0) * (0.35 + 0.65 * seg);
    float halo = exp(-abs(r - rad) * 26.0) * 0.18;
    ringAcc += (ring + halo) * (1.0 - fi * 0.15);
  }

  float ticks = smoothstep(0.65, 0.95, sin(a * 48.0 - t * 0.4)) * exp(-abs(r - 0.51) * 95.0);
  float crossHair = (exp(-abs(uv.x) * 180.0) + exp(-abs(uv.y) * 180.0)) * smoothstep(0.55, 0.15, r) * 0.22;
  hudGlow = (ringAcc + ticks * 0.8 + crossHair) * hudRings * pulseMod;
  col += mix(cPrimary, cAccent, 0.35) * hudGlow;

  float sweepAng = mod(a - t * 1.05 + PI, TAU) - PI;
  float sweepBeam = smoothstep(0.85, 0.0, abs(sweepAng)) * smoothstep(0.0, 0.25, sweepAng + 0.85);
  float sweepMask = smoothstep(0.62, 0.12, r) * (0.4 + 0.6 * exp(-abs(r - 0.32) * 5.0));
  col += cAccent * sweepBeam * sweepMask * scanSweep * 0.65;

  float core = exp(-r * 8.5) * (0.35 + 0.25 * pulse * beat) * hudRings;
  col += cPrimary * core;

  float vig = smoothstep(1.35, 0.3, length(uv));
  col *= vig * brightness;
  col = col / (1.0 + col * 0.42);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
