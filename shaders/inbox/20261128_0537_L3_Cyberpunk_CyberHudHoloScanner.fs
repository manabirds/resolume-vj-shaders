/*{
  "DESCRIPTION": "Cyberpunk holographic HUD scanner and laser ring overlay for Layer 3.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HUD", "Cyberpunk", "Overlay"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "ringDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "scanSweep", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "gridScale", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "intensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5}
  ]
}*/

#define TAU 6.28318530

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float t = TIME * speed;
  float beat = 0.5 + 0.5 * sin(t * 2.2);
  float pBoost = 1.0 + pulse * 0.14 * beat;

  vec3 cPrimary = hsv2rgb(vec3(fract(0.53 + hueShift), 0.88, 1.0));
  vec3 cAccent = hsv2rgb(vec3(fract(0.88 + hueShift), 0.92, 1.0));
  vec3 col = vec3(0.0);

  float gFreq = mix(6.0, 18.0, gridScale);
  vec2 gUv = uv * rot2(t * 0.06) * gFreq;
  vec2 gDist = abs(fract(gUv - 0.5) - 0.5) / gFreq;
  float gridLine = smoothstep(0.0028, 0.0005, min(gDist.x, gDist.y));
  float gridMask = smoothstep(0.16, 0.38, r) * smoothstep(0.65, 0.38, r);
  col += cPrimary * gridLine * gridMask * (0.18 + 0.25 * gridScale);

  float numRings = floor(mix(2.0, 5.0, ringDensity));
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    if (fi < numRings) {
      float radius = (0.14 + fi * 0.075) * pBoost;
      float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
      float ang = atan(uv.y, uv.x + 1e-6) + t * dir * (0.35 + fi * 0.12);
      float seg = smoothstep(-0.15, 0.15, sin(ang * (2.0 + fi)));
      float dRing = abs(r - radius);
      float thin = smoothstep(0.004, 0.0008, dRing);
      float glow = exp(-dRing * 95.0) * 0.35;
      vec3 rCol = mix(cPrimary, cAccent, fi / 4.0);
      col += rCol * (thin + glow) * (0.35 + 0.65 * seg);
    }
  }

  float tickR = 0.43 * pBoost;
  float tickAng = atan(uv.y, uv.x + 1e-6) - t * 0.18;
  float ticks = smoothstep(0.75, 0.95, cos(tickAng * 36.0));
  float tickBand = smoothstep(0.014, 0.004, abs(r - tickR));
  col += cPrimary * ticks * tickBand * (0.5 + 0.5 * ringDensity);

  float sweepAng = mod(atan(uv.y, uv.x + 1e-6) - t * 0.9, TAU);
  float beam = exp(-sweepAng * 3.8) * smoothstep(0.46 * pBoost, 0.08, r);
  float leadLine = smoothstep(0.03, 0.0, sweepAng) * smoothstep(0.45 * pBoost, 0.06, r);
  col += cAccent * (beam * 0.42 + leadLine * 0.85) * scanSweep;

  vec2 cuv = uv * rot2(t * 0.12);
  float axisX = smoothstep(0.0025, 0.0006, abs(cuv.y)) * smoothstep(0.06, 0.12, abs(cuv.x)) * smoothstep(0.48, 0.38, abs(cuv.x));
  float axisY = smoothstep(0.0025, 0.0006, abs(cuv.x)) * smoothstep(0.06, 0.12, abs(cuv.y)) * smoothstep(0.48, 0.38, abs(cuv.y));
  col += cPrimary * (axisX + axisY) * 0.55;

  vec2 bUv = abs(uv) - vec2(0.38, 0.28);
  float hSeg = smoothstep(0.003, 0.0008, abs(bUv.y - 0.045)) * smoothstep(-0.002, 0.002, bUv.x) * smoothstep(0.048, 0.044, bUv.x);
  float vSeg = smoothstep(0.003, 0.0008, abs(bUv.x - 0.045)) * smoothstep(-0.002, 0.002, bUv.y) * smoothstep(0.048, 0.044, bUv.y);
  col += cAccent * max(hSeg, vSeg) * (0.6 + 0.4 * pulse * beat);

  float edgeFade = smoothstep(0.75, 0.48, r);
  col *= edgeFade * intensity * (0.85 + 0.25 * pulse * beat);
  col = clamp(col, 0.0, 1.0);

  float luma = max(col.r, max(col.g, col.b));
  gl_FragColor = vec4(col, luma);
}
