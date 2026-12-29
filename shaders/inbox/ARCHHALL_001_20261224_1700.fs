/*{
  "DESCRIPTION": "ARCHHALL v3 - Perspective architectural colonnade arch hall with receding neon light ribs and depth glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ARCHHALL", "Architecture", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uArches", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 14.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

float sdArch(vec2 p, float w, float h) {
  float top = length(vec2(p.x, max(0.0, p.y - h * 0.25))) - w;
  float sides = abs(abs(p.x) - w);
  float base = p.y < h * 0.25 ? sides : abs(top);
  return max(base, -p.y - h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int count = int(clamp(uArches, 4.0, 14.0));
  for (int i = 0; i < 14; i++) {
    if (i >= count) break;
    float z = fract(float(i) / float(count) - t * 0.32);
    float s = mix(0.22, 1.85, z * z);
    float w = 0.42 * s;
    float h = 0.45 * s;
    float d = abs(sdArch(uv + vec2(0.0, 0.08 * s), w, h));
    float fade = smoothstep(0.02, 0.35, z) * (1.0 - smoothstep(0.88, 1.0, z));
    float archGlow = (exp(-d * 48.0 / max(0.3, s)) + exp(-d * 10.0) * 0.28) * fade;
    col += pal(0.56 + z * 0.38 + t * 0.06) * archGlow;
  }

  col += pal(0.08 + t * 0.05) * exp(-length(uv) * 4.5) * 0.55;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
