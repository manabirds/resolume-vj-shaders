/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetryOrder", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowRadius", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // N-fold rotational symmetry
  float sector = 6.2831853 / symmetryOrder;
  float ma = mod(a + t * 0.5, sector) - 0.5 * sector;
  vec2 p = vec2(cos(ma), sin(ma)) * r;

  vec3 col = vec3(0.0);

  // Concentric geometric rings and polygon folds
  for (int i = 1; i <= 5; i++) {
    float fi = float(i);
    float radius = fi * 0.11 * complexity + beat * 0.02;
    float ringDist = abs(r - radius);
    float ringGlow = 0.0035 / (ringDist + 0.008);

    // Inscribed rotating diamond lines
    vec2 q = abs(p) - vec2(radius * 0.707);
    float polyDist = abs(q.x + q.y) * 0.707;
    float polyGlow = 0.0025 / (polyDist + 0.009);

    vec3 cRing = mix(primaryColor.rgb, accentColor.rgb, sin(fi + t) * 0.5 + 0.5);
    col += cRing * (ringGlow + polyGlow) * glowRadius;
  }

  // Radial sacred flower lines
  float petal = abs(sin(a * (symmetryOrder * 0.5) + t)) * (0.35 + 0.1 * beat);
  float petalDist = abs(r - petal);
  col += accentColor.rgb * (0.004 / (petalDist + 0.01)) * glowRadius;

  col = hsv2rgb(vec3(fract(hueShift + 0.0), 0.85, 1.0)) * col;
  col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
