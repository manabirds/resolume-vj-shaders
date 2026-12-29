/*{
  "DESCRIPTION": "PORTAL v3 - Swirling dimensional energy portal with spiraling runes, chromatic accretion ring, and core glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PORTAL", "Space", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 3.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float rim = exp(-abs(r - 0.36 - 0.025 * sin(a * 6.0 + t * 2.0)) * 24.0);
  float halo = exp(-abs(r - 0.36) * 6.5) * 0.45;
  float spiral = sin(a * 8.0 - r * uSwirl * 6.0 + t * 2.8);
  float inner = exp(-r * 1.9) * (0.45 + 0.55 * pow(max(0.0, 0.5 + 0.5 * spiral), 2.0));
  float outerRays = pow(max(0.0, abs(cos(a * 6.0 + r * 4.0 - t * 1.2))), 6.0) * exp(-abs(r - 0.58) * 3.2) * 0.55;

  vec3 col = pal(0.56 + r * 0.4 - t * 0.08) * (rim * 1.65 + halo + inner)
           + pal(0.08 + a * 0.16 + t * 0.1) * (outerRays + rim * 0.55);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
