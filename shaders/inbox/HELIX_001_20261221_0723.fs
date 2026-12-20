/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing Double Helix Strands [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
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
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beatMid = shapeAudio(uAudioMid);

  mat2 rotDiag = mat2(0.92388, -0.38268, 0.38268, 0.92388);
  vec2 p = rotDiag * uv;

  float phase = p.x * uTwist + t;
  float y1 = sin(phase) * 0.22;
  float y2 = -y1;
  float z1 = cos(phase);
  float z2 = -z1;

  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);

  float w1 = 0.005 + max(z1, 0.0) * 0.008;
  float w2 = 0.005 + max(z2, 0.0) * 0.008;

  vec3 col = vec3(0.0);
  vec3 col1 = mix(vec3(0.0, 0.5, 1.0), vec3(0.1, 1.0, 0.8), z1 * 0.5 + 0.5);
  vec3 col2 = mix(vec3(0.0, 0.5, 1.0), vec3(0.1, 1.0, 0.8), z2 * 0.5 + 0.5);

  col += col1 * (uGlow / max(d1, 0.002)) * (1.0 + max(z1, 0.0) * 0.8);
  col += col2 * (uGlow / max(d2, 0.002)) * (1.0 + max(z2, 0.0) * 0.8);

  float cellX = floor(p.x * uRungFreq) / uRungFreq;
  float phRung = cellX * uTwist + t;
  vec2 ptA = vec2(cellX, sin(phRung) * 0.22);
  vec2 ptB = vec2(cellX, -sin(phRung) * 0.22);
  float dRung = sdSegment(p, ptA, ptB);
  float rungAlpha = smoothstep(0.012, 0.0, dRung) * (1.0 + beatMid * 2.5);
  col += vec3(0.9, 0.98, 1.0) * rungAlpha * 0.9;

  col *= smoothstep(1.15, 0.75, abs(uv.x));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float a = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, a);
}
