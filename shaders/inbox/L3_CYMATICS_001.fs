/*{
  "DESCRIPTION": "L3_CYMATICS_001 - Symmetrical Chladni standing-wave acoustic resonance overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYMATICS", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 4.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.0, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.45, 0.25, 1.0, 1.0] }
  ]
}*/


const float PI = 3.14159265359;


float chladni(vec2 p, float n, float m) {
  return cos(n * PI * p.x) * cos(m * PI * p.y) - cos(m * PI * p.x) * cos(n * PI * p.y);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed * 0.25;


  float n1 = floor(uHarmonic) + 1.0;
  float m1 = floor(uHarmonic * 1.5) + 2.0;
  float n2 = n1 + 1.0;
  float m2 = max(m1 - 1.0, 2.0);
  float blend = 0.5 + 0.5 * sin(t + uAudioLow * 0.9);


  vec2 p = uv * (1.25 - 0.12 * uAudioLow);
  float v = mix(chladni(p, n1, m1), chladni(p, n2, m2), blend);
  float aa = max(fwidth(v), 0.002);
  float line = 1.0 - smoothstep(0.0, aa * (uLineWidth * 1.6 + uAudioHigh * 0.8), abs(v));


  float vSub = chladni(p * 1.5, n2, m1);
  float aaSub = max(fwidth(vSub), 0.002);
  float subLine = 0.32 * (1.0 - smoothstep(0.0, aaSub * 2.2, abs(vSub)));


  float centerMask = smoothstep(uCenterGap, uCenterGap + 0.14, r);
  float edgeMask = 1.0 - smoothstep(0.68, 0.98, r);
  float intensity = (line + subLine) * centerMask * edgeMask;


  vec3 col = mix(uColorA.rgb, uColorB.rgb, clamp(r * 1.1 + 0.2 * sin(t * 2.0), 0.0, 1.0));
  vec3 raw = col * intensity * (1.15 + 0.65 * uAudioLow);
  vec3 tone = raw / (vec3(1.0) + raw);


  float alpha = clamp(max(tone.r, max(tone.g, tone.b)) * 1.15, 0.0, 1.0);
  alpha = smoothstep(0.02, 0.25, alpha) * alpha;
  gl_FragColor = vec4(tone, alpha);
}
