/*{
  "DESCRIPTION": "Luminous sacred geometry mandala and infinite polygonal wireframe tunnel for Layer 4 main visuals.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "complexity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "glow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5}
  ]
}*/

#ifdef GL_ES
precision highp float;
#endif

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.55);
  vec3 b = vec3(0.5, 0.45, 0.45);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.35, 0.65);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float seg = 6.2831853 / floor(symmetry + 0.5);
  float rad = length(uv);

  vec3 col = vec3(0.015, 0.01, 0.035) * (1.2 - rad * 0.6);
  col += palette(hueShift + 0.15) * exp(-rad * 3.8) * (0.25 + 0.3 * pulse);

  for (int i = 0; i < 14; i++) {
    float fi = float(i);
    float z = fract(fi / 14.0 - t * 0.2 * tunnelDepth);
    float scale = mix(0.22, 5.2, z * z);
    float fade = smoothstep(0.0, 0.16, z) * smoothstep(1.0, 0.65, z);

    vec2 p = uv * scale;
    p *= rot(t * 0.12 + z * 1.35 + sin(t * 0.25) * 0.25);

    float a = atan(p.y, p.x + 1e-6);
    float r = length(p);
    a = abs(mod(a + 0.5 * seg, seg) - 0.5 * seg);
    vec2 kp = vec2(cos(a), sin(a)) * r;

    float ringRad = 0.82 + 0.22 * pulse * sin(t * 1.5 - z * 6.2831853);
    float dPoly = abs(kp.x - ringRad);
    float dFlower = abs(length(kp - vec2(0.52, 0.0)) - 0.38);

    vec2 fp = kp;
    for (int j = 0; j < 3; j++) {
      fp = abs(fp) - vec2(0.32, 0.18) * (0.65 + 0.55 * complexity);
      fp *= rot(0.45 + 0.15 * sin(t * 0.3 + z * 2.0));
    }
    float dWire = min(abs(fp.x), abs(fp.y));
    float dSacred = min(dPoly, mix(dFlower, dWire, complexity));

    float line = 0.011 / (abs(dSacred) + 0.009);
    float node = 0.008 / (length(kp - vec2(ringRad, 0.0)) + 0.015);
    float aura = exp(-abs(dSacred) * 5.5) * 0.28;

    vec3 layerCol = palette(hueShift + z * 0.55 + fi * 0.03 + t * 0.04);
    col += layerCol * (line + node * 0.7 + aura) * fade * glow * 0.24;
  }

  col *= 1.0 - 0.32 * dot(uv, uv);
  col = 1.0 - exp(-col * 1.25);
  gl_FragColor = vec4(col, 1.0);
}