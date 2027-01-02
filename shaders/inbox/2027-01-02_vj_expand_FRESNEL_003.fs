/*{
  "DESCRIPTION": "FRESNEL_003 - Full-bleed prismatic Fresnel lens caustic field v3 (hero) with radial dispersion ridges and bright edge-to-edge energy",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["FRESNEL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.5, "MAX": 6.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.36, "MIN": 0.3, "MAX": 2.3 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.22, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);


  // Dual overlapping stepped Fresnel lens centers spanning full 16:9 frame
  vec2 c1 = vec2(sin(t * 0.42) * 0.55, cos(t * 0.31) * 0.35);
  vec2 c2 = vec2(-cos(t * 0.37) * 0.55, sin(t * 0.49) * 0.35);
  float d1 = length(p - c1);
  float d2 = length(p - c2);


  float step1 = abs(fract(d1 * d1 * 0.28 - t * 0.45) - 0.5);
  float step2 = abs(fract(d2 * d2 * 0.28 + t * 0.38) - 0.5);


  float ring1 = exp(-step1 * 14.0);
  float ring2 = exp(-step2 * 14.0);
  float halo1 = exp(-step1 * 4.2) * 0.38;
  float halo2 = exp(-step2 * 4.2) * 0.38;


  // Radial optical dispersion facets
  float facetWave = abs(sin(a * 10.0 + r * 2.2 - t * 0.9));
  float ray = exp(-facetWave * 16.0) * (0.65 + 0.55 * uAudioHigh);


  // Interference ridge where both Fresnel fields align
  float caustic = exp(-abs(step1 - step2) * 20.0) * 0.72;


  vec3 col = vec3(0.0);
  col += uColorA.rgb * (ring1 * 1.15 + halo1);
  col += uColorB.rgb * (ring2 * 1.15 + halo2);
  col += mix(uColorGold.rgb, vec3(1.0), 0.36) * (caustic + ray * 0.55);


  // Ambient optical sheen so 16:9 edges stay bright
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.12;
  col *= uGlow * (0.94 + 0.30 * uAudioLow);


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}