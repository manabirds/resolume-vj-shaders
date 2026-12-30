/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp spectral star nodes glide along interwoven elliptical orbits across pitch blackness, snapping luminous hairline bridges between near neighbors while pinpoint telemetry packets race from hub to hub.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.15, "MAX": 0.7 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b, out float proj) {
  vec2 pa = p - a, ba = b - a;
  proj = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * proj);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aLow = shapeAudio(uAudioLow);
  
  const int MAX_NODES = 12;
  vec2 nodes[MAX_NODES];
  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float phaseNode = fi * (6.2831853 / float(MAX_NODES));
    float rad = (0.28 + 0.18 * sin(t * 0.5 + fi * 1.3)) * uScale;
    nodes[i] = vec2(sin(t + phaseNode) * rad, cos(t * 1.3 + phaseNode * 1.5) * (rad * 0.7));
  }
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < MAX_NODES; i++) {
    for (int j = i + 1; j < MAX_NODES; j++) {
      float distNodes = distance(nodes[i], nodes[j]);
      if (distNodes < uLinkDist) {
        float h;
        float dLine = sdSegment(uv, nodes[i], nodes[j], h);
        float prox = 1.0 - (distNodes / uLinkDist);
        float edgeLine = smoothstep(0.003, 0.0, dLine) * prox;
        float glowLine = exp(-dLine * 45.0) * prox * 0.4;
        
        float pktPos = fract(t * uPulseSpeed * 0.3 + float(i + j) * 0.17);
        float dPkt = length(uv - mix(nodes[i], nodes[j], pktPos));
        float packet = exp(-dPkt * 70.0) * (1.5 + aLow * 2.0);
        
        vec3 edgeCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.3, 0.95, 0.7), float((i+j)%2));
        col += edgeCol * (edgeLine + glowLine) * uGlow;
        col += vec3(0.9, 0.98, 1.0) * packet * uGlow;
      }
    }
    
    float dN = length(uv - nodes[i]);
    float nodeDot = smoothstep(0.008, 0.0, dN) * 2.0;
    float nodeRing = smoothstep(0.002, 0.0, abs(dN - 0.025)) * 0.8;
    float nodeGlow = exp(-dN * 25.0) * 0.6;
    col += vec3(0.85, 0.95, 1.0) * (nodeDot + nodeRing + nodeGlow) * uGlow;
  }
  
  if (uCenterDim > 0.0) col *= smoothstep(0.05, 0.35, length(uv));
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
