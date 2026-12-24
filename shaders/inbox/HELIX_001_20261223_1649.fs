/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Double Helix Strand Overlay",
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

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float rot = 0.5235987; // 30 degrees tilt
  mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  vec2 p = rotM * uv;
  
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = shapeAudio(uAudioMid);
  
  float phase1 = p.x * uTwist + tLoop * 2.0;
  float y1 = sin(phase1) * 0.22;
  float y2 = -y1;
  float z1 = cos(phase1);
  float z2 = -z1;
  
  // Strand 1 and 2 distance
  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);
  
  float thick1 = 0.006 + 0.004 * (z1 * 0.5 + 0.5);
  float thick2 = 0.006 + 0.004 * (z2 * 0.5 + 0.5);
  
  float strand1 = smoothstep(thick1 + 0.003, thick1, d1) + (uGlow / (d1 + 0.008)) * (z1 * 0.4 + 0.6);
  float strand2 = smoothstep(thick2 + 0.003, thick2, d2) + (uGlow / (d2 + 0.008)) * (z2 * 0.4 + 0.6);
  
  vec3 col = vec3(0.0);
  col += strand1 * vec3(0.1, 0.9, 0.95);
  col += strand2 * vec3(0.1, 0.95, 0.55);
  
  // Rungs / Bridges
  float cellW = 1.0 / uRungFreq;
  float cellIdx = floor(p.x * uRungFreq);
  float rungX = (cellIdx + 0.5) * cellW;
  float rPhase = rungX * uTwist + tLoop * 2.0;
  float ry1 = sin(rPhase) * 0.22;
  float ry2 = -ry1;
  float rz = cos(rPhase);
  
  float dRung = sdSegment(p, vec2(rungX, ry1), vec2(rungX, ry2));
  float rungAlpha = smoothstep(0.004, 0.0005, dRung) + (uGlow * 0.6 / (dRung + 0.008));
  rungAlpha *= (rz * 0.45 + 0.55) * (1.0 + midAudio * 2.5);
  
  col += rungAlpha * vec3(0.9, 0.95, 1.0);
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
