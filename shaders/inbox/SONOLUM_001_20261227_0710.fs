/*{
  "DESCRIPTION": "SONOLUM v3 - Acoustic cavitation sonoluminescence core with concentric pressure shock shells and flash glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SONOLUM", "Wave", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.14, 0.44, 0.72)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float breath = 0.2 + 0.12 * sin(t * 2.4);
  float bubble = abs(r - breath - 0.02 * sin(a * 8.0 - t * 3.0));
  float shell = exp(-bubble * 32.0) + exp(-bubble * 8.5) * 0.35;

  float flash = pow(max(0.0, 0.5 + 0.5 * sin(t * 2.4 - 1.2)), 5.0);
  float core = exp(-r * (14.0 - 6.0 * flash)) * (0.85 + 1.45 * flash);
  float pressure = pow(max(0.0, abs(sin(r * uFreq - t * 3.8 + 0.5 * sin(a * 4.0)))), 4.0) * exp(-r * 1.15);

  vec3 col = vec3(0.92, 0.96, 1.0) * core + pal(0.55 + r * 0.35 - t * 0.08) * (shell * 1.15 + pressure * 0.85);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
