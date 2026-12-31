/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin glowing strands coil upward in a helical structure, connected by periodic transverse energy rungs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioMod = shapeAudio(uAudioMid);

  vec2 p = uv;
  float angle = 0.3;
  mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
  p = rot * p;

  float y1 = sin(p.x * uTwist + t);
  float y2 = -y1;
  float depth1 = cos(p.x * uTwist + t);
  float depth2 = -depth1;

  float dist1 = abs(p.y - y1);
  float dist2 = abs(p.y - y2);

  vec3 col = vec3(0.0);

  float thick1 = 0.008 + max(0.0, depth1) * 0.006;
  float thick2 = 0.008 + max(0.0, depth2) * 0.006;

  float str1 = uGlow / max(dist1, 0.001) * (0.6 + max(0.0, depth1) * 0.4);
  float str2 = uGlow / max(dist2, 0.001) * (0.6 + max(0.0, depth2) * 0.4);

  col += vec3(0.0, 0.85, 1.0) * str1;
  col += vec3(0.0, 1.0, 0.5) * str2;

  float rungIndex = floor((p.x + t * 0.2) * uRungFreq);
  float rungPos = (rungIndex / uRungFreq) - t * 0.2;
  if (abs(p.x - rungPos) < 0.04) {
    vec2 sa = vec2(rungPos, sin(rungPos * uTwist + t));
    vec2 sb = vec2(rungPos, -sin(rungPos * uTwist + t));
    float dRung = sdSegment(p, sa, sb);
    float rungGlow = uGlow * 1.5 / max(dRung, 0.002) * (1.0 + audioMod * 2.0);
    col += vec3(0.8, 0.9, 1.0) * rungGlow;
  }

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  col *= smoothstep(1.15, 0.75, abs(uv.x));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
