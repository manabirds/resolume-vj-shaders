/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlinked frequency nodes exchange glowing data pulses across geometric triangulation lines in deep space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define MAX_NODES 14

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed * 0.6;
  float audioBass = shapeAudio(uAudioLow);
  float audioMid = shapeAudio(uAudioMid);
  float audioHigh = shapeAudio(uAudioHigh);

  vec3 col = vec3(0.0);
  vec2 nodes[MAX_NODES];

  for (int i = 0; i < MAX_NODES; i++) {
    float fi = float(i);
    float ang = fi * 2.4 + t * (0.2 + mod(fi, 3.0) * 0.1);
    float rad = (0.3 + 0.25 * sin(fi * 1.5 + t * 0.5)) * uScale * (1.0 + audioBass * 0.2);
    nodes[i] = vec2(cos(ang), sin(ang)) * rad;
    
    float dNode = length(uv - nodes[i]);
    float ring = abs(sin(dNode * 30.0 - t * 4.0)) * smoothstep(0.1, 0.0, dNode);
    col += vec3(0.1, 0.7, 1.0) * ring * uGlow * (1.0 + audioHigh);
    
    float core = smoothstep(0.03, 0.0, dNode);
    col += vec3(0.8, 0.9, 1.0) * core * 1.5;
  }

  for (int i = 0; i < MAX_NODES; i++) {
    for (int j = i + 1; j < MAX_NODES; j++) {
      float dist = distance(nodes[i], nodes[j]);
      if (dist < uLinkDist) {
        float dSeg = sdSegment(uv, nodes[i], nodes[j]);
        float line = smoothstep(0.008, 0.002, dSeg);
        float pulsePos = fract(t * uPulseSpeed + float(i * 7 + j) * 0.17);
        vec2 pCoord = mix(nodes[i], nodes[j], pulsePos);
        float pulse = smoothstep(0.06, 0.0, length(uv - pCoord));
        
        vec3 edgeCol = mix(vec3(0.0, 0.4, 0.9), vec3(0.9, 0.2, 0.8), float(i) / float(MAX_NODES));
        col += edgeCol * line * (0.4 + audioMid * 0.6) * uGlow;
        col += vec3(1.0, 1.0, 1.0) * pulse * 2.0 * (1.0 + audioBass);
      }
    }
  }

  float centerDist = length(uv);
  float safeMask = smoothstep(uCenterDim * 0.3, uCenterDim * 0.8, centerDist);
  col *= mix(0.2, 1.0, safeMask);

  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
