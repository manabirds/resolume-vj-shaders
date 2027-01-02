/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA laser scan wings trace razor-sharp mirrored vector polygons across pure pitch-black air, burning blazing white pinpoint dwell flashes wherever beams snap sharply around corner vertices.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define TWO_PI 6.28318530718

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 26.0) + exp(-length(p - b) * 26.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x); // Bilateral wing symmetry

  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float audioPunch = pow(clamp(sin(t * 4.0) * 0.5 + 0.5, 0.0, 1.0), 3.0) * uAudioGain;

  vec3 col = vec3(0.0);
  vec2 v[6];
  float spread = uSpread * (0.9 + 0.2 * sin(t));

  v[0] = vec2(0.06, -0.35);
  v[1] = vec2(0.18 * spread, -0.15 + 0.08 * sin(t * 1.5));
  v[2] = vec2(0.48 * spread, -0.05 + 0.12 * cos(t * 1.2));
  v[3] = vec2(0.65 * spread,  0.22 + 0.10 * sin(t * 2.0));
  v[4] = vec2(0.35 * spread,  0.38 + 0.05 * cos(t * 1.7));
  v[5] = vec2(0.08,  0.15);

  for (int i = 0; i < 5; i++) {
    float dwell;
    float d = sdSegmentDwell(uv, v[i], v[i + 1], dwell);

    float beam = (0.0012 * uGlow) / (d + 0.001);
    float vertexHotspot = dwell * uDwell * (1.2 + 2.0 * audioPunch);

    vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), float(i) / 4.0);
    col += beamCol * beam + vec3(1.0) * vertexHotspot;
  }

  // Bridge back
  float dwellB;
  float dB = sdSegmentDwell(uv, v[5], v[0], dwellB);
  col += vec3(0.0, 0.9, 1.0) * ((0.0012 * uGlow) / (dB + 0.001)) + vec3(1.0) * dwellB * uDwell;

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
