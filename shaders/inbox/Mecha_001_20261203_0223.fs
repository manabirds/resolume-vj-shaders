/*{
  "DESCRIPTION": "Mecha_001 - Full-bleed futuristic mecha HUD panel & circuit blueprint v3 with sweeping telemetry scanlines",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Mecha", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.38, 0.12, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.34, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 41.2);
  return fract(p.x * p.y);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.28, 0.0);
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  float h = hash21(ip);

  // Crisp beveled mecha panel frame
  vec2 ap = abs(fp);
  float chamfer = max(max(ap.x, ap.y), (ap.x + ap.y) * 0.72);
  float frame = exp(-abs(chamfer - 0.44) * 40.0);
  float halo = exp(-abs(chamfer - 0.44) * 9.0) * 0.38;

  // Inner circuit crosshair & corner brackets
  float trace = exp(-abs(ap.x - ap.y) * 32.0) * step(0.45, h) * step(chamfer, 0.42);
  float dotNode = exp(-length(fp) * 14.0) * step(0.55, h);

  // Sweeping vertical telemetry scanner beam across whole 16:9 deck
  float scanX = sin(t * 0.85) * 1.15;
  float scanBeam = exp(-abs(uv.x - scanX) * 14.0);
  float chase = 0.42 + 0.58 * pow(0.5 + 0.5 * sin(ip.x * 0.8 + ip.y * 0.5 - t * 3.2), 3.0);

  vec3 panelCol = mix(uColorA.rgb, uColorB.rgb, step(0.74, h));
  vec3 col = panelCol * (frame * 1.18 + halo + trace * 0.65) * chase;
  col += mix(uColorA.rgb, uColorGold.rgb, 0.5) * (scanBeam * 0.62 + dotNode * 1.1) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
