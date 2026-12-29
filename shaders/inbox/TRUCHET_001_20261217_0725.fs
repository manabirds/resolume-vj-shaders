/*{
  "DESCRIPTION": "TRUCHET_001 - Full-bleed seamless neon Truchet arc maze v3 with traveling DMX pulse waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TRUCHET", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.10, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.30, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 43.2);
  return fract(p.x * p.y);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.35, t * 0.18);
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  float h = hash21(id);
  if (h > 0.5) f.x = -f.x;

  float d1 = length(f - vec2(0.5, 0.5));
  float d2 = length(f + vec2(0.5, 0.5));
  float d = abs(min(d1, d2) - 0.5);

  float core = exp(-d * 34.0);
  float halo = exp(-d * 8.0) * 0.44;
  float wave = 0.5 + 0.5 * sin(length(id * 0.45) * 1.6 - t * 3.4);
  float spark = pow(max(0.0, sin((id.x + id.y) * 0.9 - t * 4.2)), 6.0) * core;

  vec3 arcCol = mix(uColorA.rgb, uColorB.rgb, wave);
  vec3 col = arcCol * (core * 1.25 + halo) * (0.65 + 0.55 * wave);
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * spark * (0.75 + 0.7 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
