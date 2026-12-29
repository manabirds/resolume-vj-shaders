/*{
  "DESCRIPTION": "WIREFRAME v3 - Scrolling 3D neon wireframe canyon and horizon grid with crisp depth glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["WIREFRAME", "3D", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.2 },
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
  vec3 col = vec3(0.0);

  float horizon = 0.06 * sin(t * 0.6);
  float side = abs(uv.y - horizon);
  float depth = 1.0 / max(0.04, side);
  float px = uv.x * depth;
  float pz = depth * 0.42 + t * 2.4;

  float ridge = sin(px * 0.55) * cos(pz * 0.45) * uAmplitude;
  vec2 grid = abs(fract(vec2(px * 0.65, pz * 0.85 + ridge * 0.35)) - 0.5);
  float wireX = exp(-grid.x * 24.0);
  float wireZ = exp(-grid.y * 24.0);
  float mesh = max(wireX, wireZ);

  float fade = exp(-depth * 0.085);
  vec3 gridCol = pal(0.54 + pz * 0.04 + abs(uv.x) * 0.25) * mesh * (0.4 + 1.15 * fade);
  float glowLine = exp(-side * 16.0);

  col = gridCol + pal(0.08 + t * 0.08) * glowLine * 1.15;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
