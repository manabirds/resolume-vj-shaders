/*{
  "DESCRIPTION": "CAUSTICNET v3 - Dual-layer underwater caustic web network with bright specular refraction nodes",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CAUSTICNET", "Water", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.12, 0.42, 0.68)));
}

float causticLayer(vec2 p, float t) {
  vec2 i = p;
  float c = 0.0;
  for (int n = 0; n < 4; n++) {
    float fn = float(n + 1);
    float ts = t * (0.65 - 0.1 * fn);
    i = p + vec2(cos(ts - i.x) + sin(ts + i.y), sin(ts - i.y) + cos(ts + i.x));
    float d = length(vec2(p.x / max(0.08, abs(sin(i.x + ts))), p.y / max(0.08, abs(cos(i.y + ts)))));
    c += exp(-d * 0.45);
  }
  return c * 0.28;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  float c1 = causticLayer(p, t);
  float c2 = causticLayer(p * 1.18 + vec2(1.7, -1.2), -t * 0.85);
  float net = pow(max(0.0, c1 + c2 * 0.85), 1.8);

  vec3 col = pal(0.5 + c1 * 0.35 - t * 0.05) * net * 1.35 + vec3(0.85, 0.96, 1.0) * pow(max(0.0, net), 3.0) * 0.55;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
