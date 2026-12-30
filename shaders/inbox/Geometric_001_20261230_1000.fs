/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Recursive Apollonian circle inversions unfold into an intricate twelve-fold sacred rose window that breathes radially across the entire frame with gleaming golden-ratio tangent arcs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uIterations", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "uFiligreeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 invertCircle(vec2 p, vec2 c, float r) {
  vec2 d = p - c;
  return c + d * (r * r / max(dot(d, d), 1e-4));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(uAudioBass + audioBass, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  float a = atan(p.y, p.x);
  float r = length(p);
  float sector = 6.2831853 / 12.0;
  a = mod(a, sector) - 0.5 * sector;
  a = abs(a);
  p = vec2(cos(a), sin(a)) * r;
  float rot = t * 0.15;
  mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  p = rotM * p;
  float breath = 0.8 + 0.18 * sin(t) + 0.12 * bass;
  float dTotal = 1e5;
  float totalScale = 1.0;
  for (int i = 0; i < 6; i++) {
    if (float(i) >= uIterations) break;
    p = invertCircle(p, vec2(breath, 0.0), 0.618);
    p = fract(p * 0.5 + 0.5) * 2.0 - 1.0;
    float d = abs(length(p) - 0.5) - 0.02;
    dTotal = min(dTotal, d);
    totalScale *= 1.35;
  }
  float line = smoothstep(0.015, 0.001, dTotal);
  float glow = exp(-dTotal * 16.0) * uFiligreeGlow;
  vec3 gold = vec3(1.0, 0.78, 0.35);
  vec3 sapphire = vec3(0.1, 0.45, 0.95);
  vec3 baseCol = mix(sapphire, gold, sin(r * 4.0 - t + uHueShift * 6.28) * 0.5 + 0.5);
  vec3 col = baseCol * (line * 1.8 + glow) + vec3(line * 0.6);
  col += vec3(0.8, 0.6, 0.2) * (1.0 / (1.0 + r * r * 4.0)) * 0.25;
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
