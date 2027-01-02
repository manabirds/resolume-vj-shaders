/*{
  "DESCRIPTION": "MORPHSCOPE_003 - Full-bleed kaleidoscopic morphing prism tunnel v3 (hero) with breathing geometric lobes and bright edge-to-edge energy",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MORPHSCOPE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.6, "MIN": 1.2, "MAX": 5.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.36, "MIN": 0.3, "MAX": 2.3 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.20, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);


  // Morphing kaleidoscope fold across full 16:9 viewport
  float sides = 6.0;
  float sector = 6.2831853 / sides;
  float ka = mod(a + t * 0.28, sector) - sector * 0.5;
  vec2 kp = vec2(cos(abs(ka)), sin(abs(ka))) * r;


  float morph = sin(t * 0.75 + r * 1.4) * 0.35 + 0.18 * uAudioLow;
  vec2 q = kp;
  float lineAcc = 0.0;
  float facetAcc = 0.0;


  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    q = abs(q) - vec2(0.42 + morph * 0.25, 0.30 - morph * 0.18);
    float ang = t * 0.18 + fi * 0.45;
    float cs = cos(ang);
    float sn = sin(ang);
    q = mat2(cs, -sn, sn, cs) * q * 1.18;


    float dAxis = min(abs(q.x), abs(q.y));
    lineAcc += exp(-dAxis * 16.0) * 0.34;
    facetAcc += exp(-abs(length(q) - 0.35) * 9.0) * 0.28;
  }


  vec3 baseCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(r * 1.6 - t * 0.9 + ka * 3.0));
  vec3 col = baseCol * (lineAcc * 1.18 + facetAcc * 0.90);
  col += mix(uColorGold.rgb, vec3(1.0), 0.35) * pow(max(0.0, lineAcc), 2.0) * (0.7 + 0.6 * uAudioHigh);


  // Keep 16:9 corners bright with subtle prismatic sheen
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.12;
  col *= uGlow * (0.94 + 0.30 * uAudioLow);


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}