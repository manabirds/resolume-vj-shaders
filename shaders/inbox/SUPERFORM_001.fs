/*{
  "DESCRIPTION": "SUPERFORM v3 - Animated Gielis superformula harmonics with glowing concentric shells and edge light",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SUPERFORM", "Organic", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.02, 0.34, 0.68)));
}

float superR(float a, float m, float n1, float n2, float n3) {
  float c = pow(abs(cos(m * a * 0.25)), n2);
  float s = pow(abs(sin(m * a * 0.25)), n3);
  return pow(max(0.0001, c + s), -1.0 / max(0.25, n1));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv) / max(0.3, uScale);
  float a = atan(uv.y, uv.x);

  float m = max(3.0, uSymmetry) + sin(t * 0.35) * 1.5;
  vec3 col = vec3(0.0);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float n1 = 0.75 + 0.65 * sin(t * 0.5 + fi * 0.9);
    float n2 = 1.2 + 0.8 * cos(t * 0.4 + fi * 1.1);
    float n3 = 1.2 + 0.8 * sin(t * 0.33 + fi * 1.3);
    float sr = superR(a + t * (0.22 - fi * 0.06) + fi * 0.35, m, n1, n2, n3) * (0.13 + fi * 0.088);
    float d = abs(r - sr);
    float glow = exp(-d * (38.0 - fi * 3.0)) + exp(-d * 9.0) * 0.22;
    col += pal(fi * 0.14 + a * 0.08 + t * 0.09) * glow * (0.85 - fi * 0.07);
  }

  float rays = pow(0.5 + 0.5 * cos(a * floor(m + 0.5) * 2.0 + r * 7.0 - t * 1.8), 6.0);
  col += pal(0.42 + r * 0.3 - t * 0.05) * rays * exp(-abs(r - 0.48) * 2.4) * 0.45;
  col += pal(0.85 + t * 0.07) * exp(-r * 2.1) * 0.28;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
