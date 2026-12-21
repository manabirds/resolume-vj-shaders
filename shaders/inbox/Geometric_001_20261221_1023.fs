/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Immersive Sacred Mandala Tunnel (Layer 4)",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Kaleidoscope folding
  float sector = 6.2831853 / symmetry;
  a = abs(mod(a + t * 0.2, sector) - 0.5 * sector);
  vec2 kp = vec2(cos(a), sin(a)) * r;

  // Deep concentric geometric rings
  float z = 1.0 / max(r, 0.08);
  float tunnelCoord = mod(z * ringScale - TIME * speed * 2.0, 8.0);
  float lattice = sin(kp.x * 24.0 + sin(t)) * cos(kp.y * 24.0 + cos(t));
  float ringPattern = sin(r * 28.0 * ringScale - t * 3.0);

  float d = abs(lattice * ringPattern);
  float beam = exp(-d * 6.0) * glowIntensity;

  // Harmonic Sacred Star
  float star = abs(sin(a * symmetry + t) * 0.25 + 0.35 - r);
  beam += exp(-star * 30.0) * 1.2;

  vec3 col = 0.5 + 0.5 * cos(vec3(0.0, 1.2, 2.4) + t + hueShift * 6.28 + r * 2.5);
  col *= beam * smoothstep(0.03, 0.12, r);

  // Tonemap for rich Layer 4 aesthetic
  col = col / (col + vec3(0.9));
  gl_FragColor = vec4(col, 1.0);
}
