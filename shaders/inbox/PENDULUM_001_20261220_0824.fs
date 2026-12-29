/*{
  "DESCRIPTION": "PENDULUM v3 - Coupled harmonic pendulum wave arcs with glowing nodal orbs and phase trails",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENDULUM", "Kinetic", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(0.0001, dot(ba, ba)), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  vec2 pivot = vec2(0.0, 0.44);
  int count = int(clamp(uCount, 6.0, 28.0));

  for (int i = 0; i < 28; i++) {
    if (i >= count) break;
    float fi = float(i) / max(1.0, float(count - 1));
    float freq = 1.0 + fi * 1.15;
    float ang = 0.92 * sin(t * freq * 1.35 + fi * 0.45);
    float arm = 0.16 + fi * 0.68;
    vec2 bob = pivot + vec2(sin(ang), -cos(ang)) * arm;

    float dArc = abs(length(uv - pivot) - arm);
    float arcGlow = exp(-dArc * 90.0) * 0.22;
    float dRod = sdSeg(uv, pivot, bob);
    float rodGlow = exp(-dRod * 75.0) * 0.18;
    float dBob = length(uv - bob);
    float bobGlow = exp(-dBob * 38.0) * 1.15 + exp(-dBob * 9.5) * 0.38;

    vec3 tint = pal(fi * 0.72 + t * 0.07);
    col += tint * (arcGlow + rodGlow + bobGlow);
  }

  col += pal(0.5 + t * 0.05) * exp(-length(uv - pivot) * 18.0) * 0.7;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
