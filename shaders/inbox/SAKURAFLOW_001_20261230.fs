/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Batch 19 Hero: Layer 3 transparent sakura petal stream with pure black floor for luma alpha overlay and glowing wind ribbons (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SAKURAFLOW", "NEO_JAPAN", "LAYER3"],
  "INPUTS": [
    {
      "NAME": "uFlowSpeed",
      "LABEL": "Flow Speed",
      "TYPE": "float",
      "DEFAULT": 1.35,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uCurl",
      "LABEL": "Wind Curl",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uDensity",
      "LABEL": "Petal Density",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 1.8
    },
    {
      "NAME": "uAudioBass",
      "LABEL": "Audio Bass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 19.19);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float sdStreamPetal(vec2 p, float len, float wid) {
  vec2 q = vec2(p.x / len, p.y / wid);
  return length(q) - 1.0;
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;


  // Keep background pure black for Layer 3 luma alpha compositing
  vec3 col = vec3(0.0);


  vec3 sakuraBright = vec3(1.55, 0.52, 0.92);
  vec3 blossomWhite = vec3(1.35, 1.05, 1.25);
  vec3 windCyan = vec3(0.18, 0.92, 1.35);


  float flowT = TIME * (uFlowSpeed + uAudioBass * 0.95);


  // Flowing wind ribbon streaks across full 16:9 width
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float yWave = sin(uv.x * (2.6 + fi * 0.9) - flowT * (1.2 + fi * 0.35) + fi * 2.1) * (0.24 * uCurl);
    float yBase = (fi - 1.0) * 0.28 + yWave;
    float dRibbon = abs(uv.y - yBase);
    float ribbon = exp(-dRibbon * (24.0 + fi * 8.0));
    float dash = smoothstep(0.15, 0.85, sin(uv.x * 5.0 - flowT * (3.2 + fi) + fi * 1.7) * 0.5 + 0.5);
    col += mix(sakuraBright, windCyan, fi * 0.35) * ribbon * dash * (0.45 + uAudioBass * 0.55);
  }


  // Fast diagonal/horizontal petal stream layers
  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float scale = (4.0 + lf * 1.65) * uDensity;
    vec2 pUv = uv * rot2(-0.18) * scale;
    pUv.x -= flowT * (1.6 + lf * 0.55);
    pUv.y += sin(pUv.x * 0.55 + TIME * 1.5 + lf * 1.4) * (0.42 * uCurl);


    vec2 id = floor(pUv);
    vec2 f = fract(pUv) - 0.5;
    float rnd = hash21(id + lf * 29.1);


    float spin = TIME * (1.8 + rnd * 2.4) + rnd * 6.2831;
    vec2 offset = vec2((rnd - 0.5) * 0.32, (fract(rnd * 5.7) - 0.5) * 0.32);
    vec2 lp = (f - offset) * rot2(spin * 0.35);


    float d = sdStreamPetal(lp, 0.24 + rnd * 0.12, 0.085 + rnd * 0.03);
    float core = (1.0 - smoothstep(0.0, 0.18, d));
    float trail = exp(-max(d, 0.0) * 3.8) * 0.42;


    vec3 tint = mix(sakuraBright, blossomWhite, smoothstep(0.35, 0.9, rnd));
    col += tint * (core * 1.15 + trail * (0.7 + uAudioBass * 0.5)) * exp(-lf * 0.22);
  }


  col = 1.0 - exp(-col * 1.28);


  // Compute alpha from luminance so Layer 3 overlays cleanly
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.25, luma);


  gl_FragColor = vec4(col, alpha);
}