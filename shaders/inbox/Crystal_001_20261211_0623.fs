/*{
  "DESCRIPTION": "Crystal_001 - Full-bleed prismatic faceted diamond crystal lattice v3 with caustic beams and specular rainbow shimmer",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Crystal", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.12, 0.95, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.24, 1.0, 1.0] },
    { "NAME": "uColorSpark", "TYPE": "color", "DEFAULT": [1.0, 0.92, 0.58, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = rot2(sin(t * 0.22) * 0.25) * uv * uScale;
  p += vec2(sin(t * 0.31), cos(t * 0.27)) * 0.35;

  vec2 ip = floor(p);
  vec2 fp = fract(p);

  float minDist = 8.0;
  float secondDist = 8.0;
  vec2 bestId = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 nb = vec2(float(x), float(y));
      vec2 h = hash22(ip + nb);
      vec2 pt = nb + 0.5 + 0.36 * sin(t * (0.65 + 0.45 * h.x) + 6.28318 * h);
      float d = length(pt - fp);
      if (d < minDist) {
        secondDist = minDist;
        minDist = d;
        bestId = ip + nb;
      } else if (d < secondDist) {
        secondDist = d;
      }
    }
  }

  float edge = secondDist - minDist;
  float edgeCore = exp(-edge * 28.0);
  float edgeHalo = exp(-edge * 7.2) * 0.46;

  vec2 idHash = hash22(bestId + 1.3);
  float facetWave = 0.5 + 0.5 * sin(idHash.x * 12.0 + idHash.y * 9.0 + t * 2.1 + minDist * 3.0);
  float glint = pow(max(0.0, sin(idHash.x * 20.0 - t * 3.6 + length(uv) * 4.0)), 8.0);
  float facetFill = (1.0 - smoothstep(0.05, 0.85, minDist)) * (0.12 + 0.24 * facetWave);

  // Subtle crystalline prism beams radiating across screen
  float ang = atan(uv.y, uv.x);
  float caustic = pow(max(0.0, sin(ang * 6.0 + t * 0.8) * cos(length(uv) * 5.0 - t * 1.4)), 4.0) * 0.28;

  vec3 prismCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(idHash.x * 6.283 + t * 0.75 + uv.x * 1.2));
  vec3 col = prismCol * (edgeCore * 1.35 + edgeHalo + facetFill + caustic);
  col += mix(uColorSpark.rgb, vec3(1.0), 0.52) * (edgeCore * 0.42 + glint * 0.95) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
