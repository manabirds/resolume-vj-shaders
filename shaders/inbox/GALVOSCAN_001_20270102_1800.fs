/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings trace razor-sharp geometric paths with blazing white vertex dwell glow points.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float sdSegment(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = uDwell * (exp(-length(p - a) * 35.0) + exp(-length(p - b) * 35.0));
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uSpread;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);

  vec2 p = vec2(abs(uv.x), uv.y);
  vec3 col = vec3(0.0);
  float totalDwell = 0.0;

  vec2 a = vec2(0.1, -0.5);
  vec2 b = vec2(0.5 + 0.1 * sin(t), 0.2);
  vec2 c = vec2(0.2, 0.6);

  float d1, d2;
  float seg1 = sdSegment(p, a, b, d1);
  float seg2 = sdSegment(p, b, c, d2);
  totalDwell += d1 + d2;

  float lineMask = (0.01 / max(seg1, 1e-4)) + (0.01 / max(seg2, 1e-4));
  col += vec3(0.0, 0.9, 1.0) * lineMask * uGlow;
  col += vec3(1.0, 1.0, 1.0) * totalDwell * (1.0 + bass * 2.0);

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, lum);
  gl_FragColor = vec4(col, alpha);
}
