/*{
  "DESCRIPTION": "VORONOI_001 - Full-bleed electric cellular Voronoi web v3 with glowing plasma edges and beat-pulsing nodes",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["VORONOI", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.5, "MAX": 11.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.86, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.62, 0.22, 1.0, 1.0] },
    { "NAME": "uColorNode", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.28, -t * 0.16);
  vec2 ip = floor(p);
  vec2 fp = fract(p);

  float d1 = 8.0, d2 = 8.0;
  vec2 bestId = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 nb = vec2(float(x), float(y));
      vec2 h = hash22(ip + nb);
      vec2 pt = nb + 0.5 + 0.38 * sin(t * (0.9 + 0.5 * h.y) + 6.28318 * h);
      float d = length(pt - fp);
      if (d < d1) {
        d2 = d1;
        d1 = d;
        bestId = ip + nb;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }

  float border = d2 - d1;
  float webCore = exp(-border * 26.0);
  float webHalo = exp(-border * 6.8) * 0.45;
  float node = exp(-d1 * 12.0) * (0.55 + 0.65 * uAudioLow);

  vec2 hId = hash22(bestId + 2.7);
  float pulse = 0.5 + 0.5 * sin(t * 3.0 + hId.x * 12.0 + length(uv) * 3.0);

  vec3 webCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(uv.x * 1.5 - uv.y * 1.2 + t * 0.9));
  vec3 col = webCol * (webCore * 1.32 + webHalo) * (0.72 + 0.45 * pulse);
  col += mix(uColorNode.rgb, vec3(1.0), 0.48) * node * (0.75 + 0.6 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
