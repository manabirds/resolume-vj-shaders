/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Drifting orbital frequency nodes knit delicate illuminated bridge lines across the screen perimeter while high-speed signal packets leap from vertex to vertex on rhythmic pulse cues.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const int MAX_NODES = 12;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b, out float h) {
  vec2 pa = p - a, ba = b - a;
  h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float kick = shapeAudio(uAudioLow) * 1.5 + shapeAudio(audioBass) * 1.2;

  vec2 nodes[12];
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float angle = fi * (6.2831853 / float(MAX_NODES)) + t * 0.4 * (mod(fi, 2.0) * 2.0 - 1.0);
    float r = 0.52 + 0.18 * sin(t * 1.2 + fi * 1.7);
    nodes[i] = vec2(cos(angle), sin(angle)) * r;
  }

  vec3 col = vec3(0.0);
  float pTime = TIME * uPulseSpeed * 2.5;

  for (int i = 0; i < 11; i++) {
    for (int j = 1; j < 12; j++) {
      if (j <= i) continue;
      float dNodes = distance(nodes[i], nodes[j]);
      if (dNodes < uLinkDist) {
        float h = 0.0;
        float dSeg = sdSegment(uv, nodes[i], nodes[j], h);
        float lineGlow = exp(-dSeg * 65.0) * smoothstep(uLinkDist, uLinkDist * 0.4, dNodes);

        float pulsePos = fract(pTime + float(i + j) * 0.23);
        float packet = exp(-abs(h - pulsePos) * 28.0) * (1.2 + kick * 2.0);
        col += vec3(0.0, 0.6, 1.0) * lineGlow * 0.6;
        col += vec3(0.9, 0.98, 1.0) * packet * exp(-dSeg * 40.0);
      }
    }
  }

  for (int i = 0; i < MAX_NODES; i++) {
    float dNode = length(uv - nodes[i]);
    float core = exp(-dNode * 75.0) * (1.5 + kick);
    float ring = exp(-abs(dNode - 0.035) * 110.0) * 0.9;
    col += vec3(0.1, 0.85, 1.0) * core + vec3(0.7, 0.9, 1.0) * ring;
  }

  float centerDist = length(uv);
  col *= smoothstep(uCenterDim * 0.5, uCenterDim * 0.5 + 0.2, centerDist);
  col *= uGlow;
  col = col / (col + vec3(1.0));

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
