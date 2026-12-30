/*{
  "DESCRIPTION": "AETHERLOOM_001 - Full-bleed woven luminous ribbon matrix v3 hero shader with overlapping silk interference waves, harmonic nodal sparks, and deep iridescent sheen",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["AETHERLOOM", "L4", "hero"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.45, "MIN": 0.6, "MAX": 3.0 },
    { "NAME": "uWeaveDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorWarp", "TYPE": "color", "DEFAULT": [0.08, 0.88, 1.0, 1.0] },
    { "NAME": "uColorWeft", "TYPE": "color", "DEFAULT": [0.94, 0.22, 0.82, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.36, 1.0] }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.5);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float silkWave(float coord, float along, float phase, float freq, float amp) {
  return sin(along * freq + phase) * amp
       + sin(along * freq * 1.93 - phase * 0.72) * (amp * 0.38)
       + cos(coord * 2.1 + along * 0.8 + phase * 0.45) * (amp * 0.18);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  float beat = 1.0 + 0.24 * uAudioLow;
  vec2 p = rot2(sin(t * 0.17) * 0.22 * uTwist) * (uv * uScale);


  // Full-bleed undulating silk base canvas so 16:9 corners stay rich and luminous
  float baseField = 0.5 + 0.5 * sin(p.x * 3.1 + t * 0.45 + sin(p.y * 2.6 - t * 0.32));
  float baseDiag = 0.5 + 0.5 * cos((p.x - p.y) * 2.8 - t * 0.38);
  vec3 col = mix(uColorWarp.rgb, uColorWeft.rgb, baseField) * (0.14 + 0.08 * baseDiag);
  col += uColorAccent.rgb * (0.04 * (0.5 + 0.5 * sin(p.x * 5.0 + p.y * 4.0 + t * 0.6)));


  float warpAcc = 0.0;
  float weftAcc = 0.0;
  float nodeAcc = 0.0;


  // Multi-strand woven warp ribbons (flowing horizontally with vertical undulation)
  float density = max(uWeaveDensity, 2.0);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float offset = (fi - 2.5) * (0.34 / (0.65 + 0.08 * density));
    float amp = (0.11 + 0.03 * sin(fi * 1.7 + t * 0.5)) * beat;
    float freq = (2.1 + 0.28 * fi) * (0.75 + 0.05 * density);
    float phase = t * (0.85 + 0.12 * fi) + fi * 1.25;


    float yCurve = p.y - offset - silkWave(p.y, p.x, phase, freq, amp);
    float dWarp = abs(yCurve);
    float coreW = exp(-dWarp * 46.0);
    float glowW = exp(-dWarp * 11.5) * 0.55;
    float sheenW = exp(-dWarp * 3.8) * 0.18;


    float overUnder = 0.62 + 0.38 * sin(p.x * freq * 1.5 + fi * 2.1 - t * 0.9);
    vec3 wCol = mix(uColorWarp.rgb, uColorAccent.rgb, 0.18 + 0.18 * sin(fi + t * 0.5));
    col += wCol * (coreW * 1.35 + glowW + sheenW) * overUnder;
    warpAcc += coreW;
  }


  // Multi-strand woven weft ribbons (flowing diagonally/vertically across the warp)
  vec2 q = rot2(1.0472 + 0.18 * cos(t * 0.21)) * p;
  for (int j = 0; j < 6; j++) {
    float fj = float(j);
    float offset = (fj - 2.5) * (0.36 / (0.65 + 0.08 * density));
    float amp = (0.12 + 0.03 * cos(fj * 1.9 - t * 0.45)) * (1.0 + 0.20 * uAudioMid);
    float freq = (2.0 + 0.25 * fj) * (0.75 + 0.05 * density);
    float phase = -t * (0.78 + 0.11 * fj) + fj * 1.48;


    float xCurve = q.x - offset - silkWave(q.x, q.y, phase, freq, amp);
    float dWeft = abs(xCurve);
    float coreF = exp(-dWeft * 44.0);
    float glowF = exp(-dWeft * 10.5) * 0.52;
    float sheenF = exp(-dWeft * 3.6) * 0.16;


    float weaveMask = 0.60 + 0.40 * cos(q.y * freq * 1.5 - fj * 1.8 + t * 0.85);
    vec3 fCol = mix(uColorWeft.rgb, uColorWarp.rgb, 0.15 + 0.15 * cos(fj * 1.3 - t * 0.45));
    col += fCol * (coreF * 1.32 + glowF + sheenF) * weaveMask;
    weftAcc += coreF;
  }


  // Harmonic luminous nodes at warp/weft intersections
  nodeAcc = clamp(warpAcc * weftAcc * 2.4, 0.0, 2.5);
  col += mix(uColorAccent.rgb, vec3(1.0), 0.45) * nodeAcc * (1.1 + 0.9 * uAudioHigh);


  // Fine shimmering micro-threads across full frame
  vec2 tile = floor(p * 10.0 + vec2(t * 0.12, -t * 0.08));
  vec2 local = fract(p * 10.0 + vec2(t * 0.12, -t * 0.08)) - 0.5;
  float r = hash21(tile);
  float sparkOn = (1.0 - smoothstep(0.08, 0.22, length(local)));
  float pulse = 0.5 + 0.5 * sin(t * 5.2 + r * 37.0);
  float glint = exp(-length(local) * 24.0) * step(0.80, r) * pulse * sparkOn;
  col += mix(uColorAccent.rgb, vec3(1.0), 0.55) * glint * (0.9 + 0.7 * uAudioHigh);


  // Final v3 exposure and exponential tone mapping (no Reinhard, no edge darkening)
  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}