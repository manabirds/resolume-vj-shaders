/*{
  "DESCRIPTION": "Voxel_001 - Full-bleed isometric neon voxel cube matrix v3 with beat-pulsing columns and glowing edge wireframes",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Voxel", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorTop", "TYPE": "color", "DEFAULT": [0.06, 0.96, 1.0, 1.0] },
    { "NAME": "uColorSide", "TYPE": "color", "DEFAULT": [0.68, 0.16, 1.0, 1.0] },
    { "NAME": "uColorEdge", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.45, t * 0.25);
  vec2 s = vec2(1.0, 1.7320508);
  vec2 a = mod(p, s) - 0.5 * s;
  vec2 b = mod(p - 0.5 * s, s) - 0.5 * s;
  bool useA = dot(a, a) < dot(b, b);
  vec2 g = useA ? a : b;
  vec2 id = floor((p - g) / s * 2.0 + 0.5);

  float wave = 0.5 + 0.5 * sin(length(id * 0.35) * 1.4 - t * 2.6 + sin(id.x * 0.5) * 1.2);
  float pulse = 0.45 + 0.55 * wave * (0.7 + 0.55 * uAudioLow);

  float ang = atan(g.y, g.x);
  float hexD = max(abs(g.x), dot(abs(g), vec2(0.5, 0.8660254)));
  float edgeOuter = exp(-abs(hexD - 0.48) * 34.0);
  float edgeHalo = exp(-abs(hexD - 0.48) * 8.5) * 0.42;

  float yLine1 = exp(-abs(g.x) * 30.0) * step(g.y, 0.0);
  float yLine2 = exp(-abs(dot(g, vec2(0.5, -0.8660254))) * 30.0) * step(0.0, g.y + g.x * 0.5);
  float yLine3 = exp(-abs(dot(g, vec2(-0.5, -0.8660254))) * 30.0) * step(0.0, g.y - g.x * 0.5);
  float seam = clamp(yLine1 + yLine2 + yLine3, 0.0, 1.0);

  vec3 faceCol = uColorSide.rgb * 0.32;
  if (ang > 0.5236 && ang < 2.6180) {
    faceCol = uColorTop.rgb * 0.55 * pulse;
  } else if (ang <= 0.5236 && ang > -1.5708) {
    faceCol = mix(uColorSide.rgb, uColorTop.rgb, 0.25) * 0.40 * pulse;
  } else {
    faceCol = uColorSide.rgb * 0.24 * pulse;
  }

  float spark = pow(max(0.0, wave), 5.0) * (0.65 + 0.65 * uAudioHigh);
  vec3 edgeCol = mix(uColorTop.rgb, uColorSide.rgb, 0.5 + 0.5 * sin(id.x * 0.4 + id.y * 0.3 + t * 0.9));

  vec3 col = faceCol * (1.0 - smoothstep(0.45, 0.50, hexD));
  col += edgeCol * (clamp(edgeOuter + seam * 0.85, 0.0, 1.4) + edgeHalo) * (0.65 + 0.65 * pulse);
  col += mix(uColorEdge.rgb, vec3(1.0), 0.45) * (edgeOuter * spark * 1.1);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
