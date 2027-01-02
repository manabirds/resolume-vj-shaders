/*{
  "DESCRIPTION": "SHATTER_003 - Full-bleed shattered prismatic crystal shards v3 (hero) with dynamic explosion drift and bright facet rims",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHATTER", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.8, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.95, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.98, 0.20, 0.78, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.30, 1.0] }
  ]
}*/


vec2 shHash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  vec2 n = floor(p);
  vec2 f = fract(p);


  float minDist = 8.0;
  float secondDist = 8.0;
  vec2 bestId = vec2(0.0);
  vec2 bestVec = vec2(0.0);


  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = shHash2(n + g);
      vec2 drift = 0.5 + 0.42 * sin(t * (0.75 + 0.25 * uAudioLow) + 6.2831 * o);
      vec2 r = g + drift - f;
      float d = dot(r, r);
      if (d < minDist) {
        secondDist = minDist;
        minDist = d;
        bestId = n + g;
        bestVec = r;
      } else if (d < secondDist) {
        secondDist = d;
      }
    }
  }


  float edgeDist = sqrt(max(secondDist, 0.0)) - sqrt(max(minDist, 0.0));
  float crack = exp(-edgeDist * 22.0);
  float crackHalo = exp(-edgeDist * 5.2) * 0.55;


  float cellRnd = fract(sin(dot(bestId, vec2(12.9898, 78.233))) * 43758.5453);
  vec3 shardCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(cellRnd * 6.2831 + t * 0.65));
  shardCol = mix(shardCol, uColorC.rgb, 0.25 + 0.35 * sin(bestVec.x * 3.5 + t * 1.1));


  // Inner facet sheen and prismatic highlight
  float facet = 0.24 + 0.38 * abs(sin(bestVec.x * 4.5 - bestVec.y * 3.2 + t * 0.9 + cellRnd * 6.28));
  float sparkle = exp(-abs(fract(edgeDist * 3.0 - t * 0.55 + cellRnd) - 0.5) * 18.0) * 0.42;


  vec3 col = shardCol * facet;
  col += mix(uColorA.rgb, vec3(1.0), 0.42) * crack * (1.35 + 0.65 * uAudioHigh);
  col += shardCol * crackHalo;
  col += uColorC.rgb * sparkle * (0.75 + 0.55 * uAudioLow);


  // Subtle ambient energy so 16:9 edges stay bright
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.12;
  col *= uGlow * (0.94 + 0.28 * uAudioLow);


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}