/*{
  "DESCRIPTION": "PULSAR v3 - Rotating relativistic neutron star pulsar with sweeping plasma jets and magnetic ring waves",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PULSAR", "Space", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.32, 0.68)));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  vec2 p = rot(t * 0.55) * uv;
  float jet = exp(-abs(p.x) * (16.0 - 5.0 * exp(-abs(p.y) * 2.5))) * exp(-r * 0.9);
  float jetCore = exp(-abs(p.x) * 48.0) * exp(-r * 1.1);
  float disk = exp(-abs(p.y) * 24.0) * exp(-abs(r - 0.28) * 6.5);

  float pulse = 0.0;
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ringR = fract(t * uPulseRate * 0.35 + fi * 0.25) * 1.05;
    float fade = 1.0 - ringR * 0.85;
    pulse += exp(-abs(r - ringR) * 26.0) * fade;
  }

  float swirl = sin(a * 6.0 - r * 14.0 + t * 2.2) * 0.5 + 0.5;
  vec3 col = pal(0.56 + r * 0.25 - t * 0.08) * (jet * 1.2 + disk * 0.9)
           + vec3(0.95, 0.98, 1.0) * (jetCore * 1.4 + exp(-r * 11.0) * 1.35)
           + pal(0.08 + swirl * 0.35 + t * 0.1) * pulse * 0.72;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
