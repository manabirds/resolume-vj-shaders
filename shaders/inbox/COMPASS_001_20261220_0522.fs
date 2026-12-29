/*{
  "DESCRIPTION": "COMPASS v3 - Orbital navigation dial with counter-rotating tick rings, cardinal needles, and glow arcs",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["COMPASS", "HUD", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.3, 0.65)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y / max(0.3, uScale);
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float rad = 0.14 + fi * 0.145;
    float spin = t * (0.45 - fi * 0.14) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0);
    float ring = exp(-abs(r - rad) * 65.0);
    float ticks = exp(-abs(sin((a + spin) * (12.0 + fi * 12.0))) * 26.0)
                * exp(-abs(r - rad) * 18.0);
    float arcSeg = smoothstep(0.15, 0.55, sin((a - spin * 1.4) * (2.0 + fi)))
                 * exp(-abs(r - rad - 0.03) * 34.0);
    col += pal(0.54 + fi * 0.12 + t * 0.05) * (ring * 0.75 + ticks * 0.55 + arcSeg * 0.7);
  }

  float needleAng = a - t * 0.32;
  float cardinal = pow(max(0.0, abs(cos(needleAng * 2.0))), 28.0) * exp(-r * 1.6);
  float subCard = pow(max(0.0, abs(sin(needleAng * 2.0))), 42.0) * exp(-r * 2.3);
  col += pal(0.08 + r * 0.4) * (cardinal * 1.45 + subCard * 0.85);

  float outerSweep = exp(-abs(r - 0.76) * 28.0) * (0.5 + 0.5 * sin(a * 4.0 + t * 1.6));
  col += pal(0.7 + a * 0.05 + t * 0.08) * outerSweep * 0.75;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
