/*{
  "DESCRIPTION": "SCANBEAM v3 - High-energy sweeping concert searchlight scan beams with intersecting lens flare nodes",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SCANBEAM", "Laser", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBeams", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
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

  int count = int(clamp(uBeams, 2.0, 12.0));
  for (int i = 0; i < 12; i++) {
    if (i >= count) break;
    float fi = float(i);
    float norm = fi / max(1.0, float(count - 1));
    float ang = 1.1 * sin(t * (0.65 + norm * 0.55) + fi * 1.45);
    vec2 dir = vec2(cos(ang), sin(ang));
    vec2 pos = vec2((norm - 0.5) * 1.1, 0.35 * sin(t * 0.5 + fi));
    float dist = abs(dot(uv - pos, vec2(-dir.y, dir.x)));
    float along = dot(uv - pos, dir);
    float beam = exp(-dist * 38.0) + exp(-dist * 9.0) * 0.32;
    float pulse = 0.6 + 0.4 * sin(along * 6.0 - t * 3.8 + fi * 1.7);
    col += pal(norm * 0.7 + t * 0.09) * beam * pulse;
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
