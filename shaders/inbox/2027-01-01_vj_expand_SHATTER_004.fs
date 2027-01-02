/*{
  "DESCRIPTION": "SHATTER_004 - Transparent sharp glass crack rays & shard outlines v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHATTER", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.42, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.10, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.32, 0.88, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.90, 0.42, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  float r = length(uv);
  float a = atan(uv.y, uv.x);


  // Radial shatter lines spinning gently
  float spoke = abs(sin(a * 7.0 + sin(r * 6.0 - t * 1.4) * 0.45 + t * 0.25));
  float ray = exp(-spoke * 26.0);
  float rayHalo = exp(-spoke * 7.0) * 0.35;


  // Angular fractured rings expanding outward
  float ringPhase = fract(r * uScale * 0.45 - t * 0.38);
  float ring = exp(-abs(ringPhase - 0.5) * 20.0);
  float zigzag = abs(sin(a * 11.0 - r * 8.0 + t * 0.8));
  float shardEdge = ring * exp(-zigzag * 10.0);


  vec3 col = vec3(0.0);
  col += uColorA.rgb * (ray * 1.25 + rayHalo) * (0.85 + 0.45 * uAudioLow);
  col += uColorB.rgb * ring * (0.75 + 0.55 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.38) * shardEdge * 1.65;


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}