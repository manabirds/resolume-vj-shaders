/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin luminous helical ribbons spiral diagonally across pure black, linked by depth-shaded glowing rung bridges that pulse rhythmically along the rotating axis.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float ang = -0.65;
  mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
  vec2 p = rot * uv;

  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioPulse = shapeAudio(uAudioMid);
  float phaseVal = p.x * uTwist + t * 4.0;

  float y1 = 0.22 * sin(phaseVal);
  float y2 = -y1;
  float z1 = cos(phaseVal);
  float z2 = -z1;

  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);

  float bright1 = (0.55 + 0.45 * z1) * (1.0 + 0.3 * audioPulse);
  float bright2 = (0.55 + 0.45 * z2) * (1.0 + 0.3 * audioPulse);

  float glow1 = (uGlow * 1.5) / max(d1, 0.001) * bright1;
  float glow2 = (uGlow * 1.5) / max(d2, 0.001) * bright2;

  float rungPhase = p.x * uRungFreq;
  float rungId = floor(rungPhase);
  float rungLocalX = (fract(rungPhase) - 0.5) / uRungFreq;
  float rungCenterX = (rungId + 0.5) / uRungFreq;
  float rungAngle = rungCenterX * uTwist + t * 4.0;
  float ryA = 0.22 * sin(rungAngle);
  float ryB = -ryA;
  float rz = cos(rungAngle);

  float dRung = sdSegment(vec2(rungLocalX, p.y), vec2(0.0, ryA), vec2(0.0, ryB));
  float rungBright = (0.4 + 0.6 * max(0.0, rz)) * (1.0 + 1.2 * audioPulse);
  float rungGlow = (uGlow * 0.8) / max(dRung, 0.001) * rungBright;

  vec3 col1 = vec3(0.0, 0.8, 1.0) * glow1;
  vec3 col2 = vec3(0.1, 1.0, 0.6) * glow2;
  vec3 colRung = vec3(0.7, 0.9, 1.0) * rungGlow;
  vec3 col = col1 + col2 + colRung;

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(1.15, 0.75, abs(uv.x));

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
