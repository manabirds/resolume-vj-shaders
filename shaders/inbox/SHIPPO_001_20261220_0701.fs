/*{
  "DESCRIPTION": "SHIPPO v3 - Glowing traditional Shippo seven-treasures interlocking circles in gold leaf and lapis indigo",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHIPPO", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale + vec2(t * 0.14, 0.0);

  vec2 f1 = fract(p) - 0.5;
  vec2 f2 = fract(p + 0.5) - 0.5;
  float rad = 0.5 + 0.03 * sin(t * 1.4 + length(uv) * 3.0);

  float d1 = abs(length(f1) - rad);
  float d2 = abs(length(f2) - rad);
  float petal = (1.0 - smoothstep(-0.02, 0.02, max(length(f1) - rad, length(f2) - rad)));

  float ring = exp(-min(d1, d2) * 36.0) + exp(-min(d1, d2) * 10.0) * 0.26;
  float pulse = 0.65 + 0.35 * sin(uv.x * 4.5 + uv.y * 3.0 - t * 1.8);

  vec3 gold = vec3(1.0, 0.8, 0.32);
  vec3 lapis = vec3(0.14, 0.36, 0.88);
  vec3 verm = vec3(0.95, 0.28, 0.22);
  vec3 col = gold * ring * pulse * 1.2 + mix(lapis, verm, 0.5 + 0.5 * sin(t * 0.7 + length(uv) * 2.5)) * petal * 0.52;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
