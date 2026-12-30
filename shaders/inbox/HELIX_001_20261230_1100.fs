/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A soaring diagonal double-helix backbone rotates smoothly in crisp pseudo-3D perspective across stark blackness, flashing incandescent depth-sorted bridge rungs wherever the counter-wound strands cross into foreground.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float aMid = shapeAudio(uAudioMid);
  
  // Diagonal coordinate system (45 degree rotation)
  vec2 p = vec2(uv.x + uv.y, uv.y - uv.x) * 0.70710678;
  
  float phase = p.x * uTwist + t;
  float strand1Y = sin(phase) * 0.16;
  float strand2Y = -strand1Y;
  float depth1 = cos(phase);
  float depth2 = -depth1;
  
  float d1 = abs(p.y - strand1Y);
  float d2 = abs(p.y - strand2Y);
  
  float w1 = 0.003 + (depth1 * 0.5 + 0.5) * 0.004;
  float w2 = 0.003 + (depth2 * 0.5 + 0.5) * 0.004;
  
  float core1 = smoothstep(w1, 0.0, d1) * (1.0 + (depth1 * 0.5 + 0.5) * 0.8);
  float core2 = smoothstep(w2, 0.0, d2) * (1.0 + (depth2 * 0.5 + 0.5) * 0.8);
  
  float glow1 = (uGlow / (d1 + 0.005)) * (0.8 + depth1 * 0.3);
  float glow2 = (uGlow / (d2 + 0.005)) * (0.8 + depth2 * 0.3);
  
  // Bridge rungs
  float rungIndex = floor(p.x * uRungFreq);
  float rungX = (rungIndex + 0.5) / uRungFreq;
  float rungPhase = rungX * uTwist + t;
  vec2 rA = vec2(rungX, sin(rungPhase) * 0.16);
  vec2 rB = vec2(rungX, -sin(rungPhase) * 0.16);
  
  float dRung = sdSeg(p, rA, rB);
  float rungDepth = cos(rungPhase);
  float rungCore = smoothstep(0.003, 0.0, dRung) * step(0.0, rungDepth);
  float rungGlow = (uGlow * 0.7 / (dRung + 0.005)) * (1.2 + aMid * 2.0);
  
  vec3 col = vec3(0.0, 0.9, 1.0) * (core1 + glow1);
  col += vec3(0.1, 1.0, 0.5) * (core2 + glow2);
  col += vec3(0.9, 0.95, 1.0) * (rungCore * 1.5 + rungGlow);
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
