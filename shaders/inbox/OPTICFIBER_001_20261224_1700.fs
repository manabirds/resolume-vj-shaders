/*{
  "DESCRIPTION": "OPTICFIBER_001_20261224_1700 - Full-bleed radial optic fiber light-burst v3 with high-speed data packets and dual-direction twisting strands",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["OPTICFIBER", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uStrands", "TYPE": "float", "DEFAULT": 36.0, "MIN": 18.0, "MAX": 64.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCore", "TYPE": "color", "DEFAULT": [0.06, 0.94, 1.0, 1.0] },
    { "NAME": "uColorTip", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.78, 1.0] },
    { "NAME": "uColorSpark", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.38, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

vec3 fiberLayer(float r, float ang, float count, float twistDir, float t, float seedOff, float aHigh, vec3 colA, vec3 colB, vec3 colSp) {
  float warpedAng = ang + twistDir * uTwist * r * (1.0 + 0.25 * sin(t * 0.85)) + 0.08 * sin(r * 5.0 - t * 1.4 * twistDir);
  float normAng = (warpedAng / 6.2831853 + 0.5) * count;
  float idx = floor(normAng);
  float fracA = fract(normAng) - 0.5;
  float rnd = hash11(idx + seedOff);
  float rnd2 = hash11(idx * 1.73 + seedOff + 19.3);

  // Perspective strand width (keeps fibers crisp and visible to 16:9 corners)
  float angularDist = abs(fracA) * (0.35 + r * 0.85);
  float strandCore = exp(-angularDist * 52.0);
  float strandHalo = exp(-angularDist * 13.0) * 0.32;

  // High-speed traveling light packets shooting outward along each fiber
  float pktSpeed = 0.65 + rnd * 1.15;
  float pktPos = fract(r * (0.85 + 0.45 * rnd2) - t * pktSpeed + rnd * 7.0);
  float packet = exp(-pow((pktPos - 0.5) * 7.5, 2.0));
  float beadTip = exp(-pow((pktPos - 0.58) * 18.0, 2.0));

  // Secondary micro-pulse ripple
  float ripple = 0.35 + 0.65 * sin(r * 10.0 - t * 3.8 + rnd * 6.2831853);

  vec3 strandCol = mix(colA, colB, fract(rnd + r * 0.45));
  vec3 c = strandCol * (strandCore * (0.28 + 0.95 * packet * (0.8 + 0.4 * aHigh) + 0.22 * ripple) + strandHalo * (0.22 + 0.62 * packet));
  c += mix(colSp, vec3(1.0), 0.5) * strandCore * beadTip * (1.25 + 0.75 * aHigh);
  return c;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float count = max(floor(uStrands + 0.5), 18.0);

  vec3 col = vec3(0.0);
  // Dual counter-twisting fiber bundles for deep volumetric feel
  col += fiberLayer(r, ang, count, 1.0, t, 1.0, uAudioHigh, uColorCore.rgb, uColorTip.rgb, uColorSpark.rgb);
  col += fiberLayer(r, ang, count * 0.66, -1.0, t * 0.82, 41.7, uAudioHigh, uColorTip.rgb, uColorCore.rgb, uColorSpark.rgb) * 0.78;

  // Luminous radial core pulse at the origin (no black cutout)
  float originCore = exp(-r * 9.5) * (0.85 + 0.55 * uAudioLow);
  float originHalo = exp(-r * 3.2) * 0.30 * (0.7 + 0.5 * uAudioLow);
  col += mix(uColorCore.rgb, vec3(1.0), 0.55) * originCore;
  col += mix(uColorTip.rgb, uColorCore.rgb, 0.5) * originHalo;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
