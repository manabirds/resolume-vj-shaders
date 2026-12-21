/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Audio-reactive orbiting node constellation with traveling laser pulses.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.15, "MAX": 0.8 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  float kick = shapeAudio(uAudioLow);
  float mid = shapeAudio(uAudioMid);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  const int MAX_NODES = 12;
  vec2 nodes[MAX_NODES];
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float rad = 0.22 + 0.18 * mod(fi, 3.0) + mid * 0.05;
    float spd = (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (0.8 + 0.2 * fi);
    float angle = fi * (6.2831853 / float(MAX_NODES)) + t * spd * 0.5;
    nodes[i] = vec2(cos(angle), sin(angle)) * rad;
  }

  vec3 col = vec3(0.0);
  for (int i = 0; i < MAX_NODES; i++) {
    for (int j = i + 1; j < MAX_NODES; j++) {
      float dist = length(nodes[i] - nodes[j]);
      if (dist < uLinkDist) {
        float d = sdSegment(uv, nodes[i], nodes[j]);
        float lineW = abs(d) / max(fwidth(d), 1e-4);
        float lineAlpha = clamp(1.0 - lineW * 0.5, 0.0, 1.0) * (1.0 - dist / uLinkDist);
        
        vec2 dir = normalize(nodes[j] - nodes[i]);
        float proj = dot(uv - nodes[i], dir) / dist;
        float pulsePos = fract(TIME * uPulseSpeed * 0.25 + float(i + j) * 0.1);
        float pulse = smoothstep(0.08, 0.0, abs(proj - pulsePos)) * (1.0 + kick * 2.0);
        
        vec3 linkCol = mix(vec3(0.1, 0.5, 0.9), vec3(0.3, 0.9, 1.0), pulse);
        col += linkCol * (lineAlpha * 0.8 + pulse * (0.003 * uGlow / max(d * d + 0.0003, 1e-5)));
      }
    }
  }

  for (int i = 0; i < MAX_NODES; i++) {
    float nd = length(uv - nodes[i]);
    float pt = smoothstep(0.02, 0.004, nd);
    float ring = smoothstep(0.004, 0.0, abs(nd - 0.035 - kick * 0.015));
    float g = 0.002 * uGlow / max(nd * nd + 0.0002, 1e-5);
    col += vec3(0.5, 0.85, 1.0) * (pt * 2.0 + ring + g);
  }

  if (uCenterDim) {
    float centerMask = smoothstep(0.06, 0.22, length(uv));
    col *= centerMask;
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
