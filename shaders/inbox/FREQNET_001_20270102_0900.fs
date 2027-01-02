/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Analytical harmonic nodes glide along elliptical trajectories, snapping luminous synaptic filaments between nearby neighbors and firing traveling signal sparks across pure black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegment(vec2 p, vec2 a, vec2 b, out float proj) {
  vec2 pa = p - a, ba = b - a;
  proj = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * proj);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.2 + 0.15 * sin(TIME * 3.0)), 0.0, 1.0), 2.5);

  const int NUM_NODES = 12;
  vec2 nodes[12];
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float p1 = tLoop + fi * 0.5235987;
    float p2 = tLoop * 1.5 + fi * 0.785398;
    nodes[i] = vec2(sin(p1) * (1.1 + 0.4 * cos(fi * 1.7)), cos(p2) * (0.8 + 0.3 * sin(fi * 2.3))) * uScale;
  }

  vec3 col = vec3(0.0);
  vec3 linkCol = vec3(0.15, 0.7, 1.0);
  vec3 pulseCol = vec3(1.0, 0.95, 0.8);

  for (int i = 0; i < 12; i++) {
    for (int j = i + 1; j < 12; j++) {
      float distNodes = distance(nodes[i], nodes[j]);
      if (distNodes < uLinkDist) {
        float h;
        float dSeg = sdSegment(uv, nodes[i], nodes[j], h);
        float linkFade = 1.0 - (distNodes / uLinkDist);
        float beam = exp(-dSeg * 120.0) * linkFade;
        float glow = exp(-dSeg * 22.0) * uGlow * linkFade * 0.5;
        float pulsePos = fract(TIME * uPulseSpeed * 0.2 + float(i + j) * 0.17);
        float pulseSpark = exp(-pow((h - pulsePos) * 14.0, 2.0)) * (1.2 + 2.5 * lowKick);
        col += (linkCol * (beam + glow) + pulseCol * pulseSpark * exp(-dSeg * 90.0)) * linkFade;
      }
    }
  }

  for (int i = 0; i < 12; i++) {
    float dNode = length(uv - nodes[i]);
    float core = exp(-dNode * 160.0) * 1.5;
    float ring = exp(-pow(abs(dNode - 0.022) * 90.0, 2.0)) * 0.6;
    col += vec3(0.3, 0.85, 1.0) * (core + ring * (1.0 + lowKick));
  }

  float centerSafe = smoothstep(uCenterDim * 0.8, uCenterDim * 1.2, length(uv));
  col *= centerSafe;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
