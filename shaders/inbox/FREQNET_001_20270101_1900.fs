/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A web of glowing vertex nodes interlinks via flashing data fibers that fire digital packets across the dark void in synchronization with audio transients.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.1, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec3 col = vec3(0.0);
  const int MAX_NODES = 12;
  vec2 nodes[MAX_NODES];
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float ang = fi * 0.5235987 + t * (0.2 + fi * 0.03);
    float rad = 0.35 + 0.15 * sin(fi * 1.7 + t);
    nodes[i] = vec2(cos(ang), sin(ang)) * rad;
  }
  float audioBoost = shapeAudio(uAudioLow) * 2.0;
  for (int i = 0; i < MAX_NODES; i++) {
    float dNode = length(uv - nodes[i]);
    col += vec3(0.2, 0.8, 1.0) * (0.015 / (dNode + 0.01)) * uGlow;
    for (int j = i + 1; j < MAX_NODES; j++) {
      vec2 a = nodes[i];
      vec2 b = nodes[j];
      float dist = length(a - b);
      if (dist < uLinkDist) {
        vec2 pa = uv - a, ba = b - a;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dSeg = length(pa - ba * h);
        float line = smoothstep(0.005, 0.0, dSeg);
        float pulse = fract(t * uPulseSpeed + float(i + j) * 0.25);
        float packet = smoothstep(0.05, 0.0, abs(h - pulse));
        col += vec3(0.1, 0.5, 1.0) * line * 0.6;
        col += vec3(1.0, 1.0, 1.0) * packet * (1.0 + audioBoost) * uGlow;
      }
    }
  }
  col *= (1.0 - uCenterDim * smoothstep(0.8, 0.0, length(uv)));
  col = acesApprox(col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
