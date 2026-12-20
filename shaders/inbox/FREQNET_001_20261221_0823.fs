/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio Reactive Constellation Network [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.36, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSeg(vec2 p, vec2 a, vec2 b, out float h) {
  vec2 pa = p - a, ba = b - a;
  h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  const int NUM_NODES = 12;
  vec2 nodes[12];
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float a = fi * (6.2831853 / 12.0) + t * (0.2 + mod(fi, 3.0) * 0.1);
    float rad = 0.22 + 0.18 * sin(t * 0.8 + fi * 1.5);
    nodes[i] = vec2(cos(a), sin(a)) * rad;
  }

  vec3 col = vec3(0.0);
  for (int i = 0; i < 12; i++) {
    for (int j = i + 1; j < 12; j++) {
      float dNodes = distance(nodes[i], nodes[j]);
      if (dNodes < uLinkDist) {
        float h = 0.0;
        float d = sdSeg(uv, nodes[i], nodes[j], h);
        float edgeFade = 1.0 - (dNodes / uLinkDist);
        float line = smoothstep(0.003, 0.0, d);
        float glow = exp(-d * 60.0) * 0.35 * uGlow;

        float pulse = sin(h * 6.28318 - t * uPulseSpeed);
        pulse = smoothstep(0.7, 1.0, pulse) * (1.0 + kick * 3.0);

        vec3 lCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.3, 1.0, 0.6), h);
        col += (lCol * (line + glow) + vec3(1.0) * pulse * line * 2.0) * edgeFade;
      }
    }
    float dNode = length(uv - nodes[i]);
    float nDot = smoothstep(0.012, 0.0, dNode);
    float nRing = smoothstep(0.003, 0.0, abs(dNode - 0.022));
    col += vec3(1.0) * nDot * 2.0 + vec3(0.0, 0.9, 1.0) * nRing * 1.5;
  }

  float cSafe = smoothstep(0.05, 0.25, length(uv) + (1.0 - uCenterDim));
  col *= cSafe;
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
