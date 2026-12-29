/*{
  "DESCRIPTION": "TUNNEL_NEON_001 - Full-bleed sonic equalizer ring tunnel v3 with beat-modulated wave wobble and flying neon rings",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TUNNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.78, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.68, 0.16, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.56, 0.16, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = max(length(uv), 0.025);
  float ang = atan(uv.y, uv.x);
  float depth = 1.0 / r;

  // Sonic harmonic wobble riding each concentric ring
  float wobble = 0.08 * sin(ang * 6.0 - t * 2.8 + depth * 1.4) * (0.65 + 0.55 * uAudioLow)
               + 0.04 * cos(ang * 12.0 + t * 3.6);
  float ringCoord = (depth + wobble) * (uRings * 0.38) - t * 2.8;
  float ringIdx = floor(ringCoord);
  float dRing = abs(fract(ringCoord) - 0.5);

  float core = exp(-dRing * 32.0);
  float halo = exp(-dRing * 7.8) * 0.46;
  float chase = 0.38 + 0.62 * pow(0.5 + 0.5 * sin(ringIdx * 0.75 - t * 4.5 + ang * 2.0), 3.0);
  float farMask = smoothstep(0.03, 0.18, r);
  float centerCore = exp(-r * 7.0) * (0.9 + 0.55 * uAudioLow);

  vec3 ringCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(ringIdx * 0.42 - t * 0.95));
  vec3 col = ringCol * (core * 1.24 + halo) * chase * farMask;
  col += mix(uColorC.rgb, vec3(1.0), 0.45) * centerCore * (0.85 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
