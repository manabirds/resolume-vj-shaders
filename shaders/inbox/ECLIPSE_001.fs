/*{
  "DESCRIPTION": "ECLIPSE v3 - Total solar eclipse corona with diamond-ring flare, magnetic streamers, and atmospheric glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ECLIPSE", "Space", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.12, "MAX": 0.42 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.22, 0.52)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float edge = r - uRadius;
  float rim = exp(-abs(edge) * 34.0) * smoothstep(-0.025, 0.005, edge);
  float streamers = 0.55 + 0.45 * sin(a * 7.0 + sin(a * 3.0 - t * 0.8) * 1.4 - t * 0.6);
  float corona = exp(-max(0.0, edge) * 5.2) * smoothstep(-0.01, 0.02, edge) * streamers;

  float beadAng = t * 0.42;
  vec2 beadPos = vec2(cos(beadAng), sin(beadAng)) * uRadius;
  float diamond = exp(-length(uv - beadPos) * 14.0) * 1.45;
  float flareStreak = exp(-abs(uv.y - beadPos.y) * 26.0) * exp(-abs(uv.x - beadPos.x) * 2.2) * 0.65;

  vec3 col = pal(0.08 + max(0.0, edge) * 0.6 + t * 0.04) * (rim * 1.45 + corona * 1.15)
           + vec3(1.0, 0.96, 0.88) * (diamond + flareStreak);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
