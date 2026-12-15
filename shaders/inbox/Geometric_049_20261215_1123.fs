/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "depthLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdPoly(vec2 p, float r, int n) {
  float an = 6.2831853 / float(n);
  float a = atan(p.x, p.y) + an * 0.5;
  float bn = floor(a / an);
  p = rot2D(-bn * an) * p;
  return abs(p.y - r);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.0);
  int sym = int(floor(symmetry));
  
  // Multi-tier kaleidoscopic fractal rings
  for (int i = 1; i <= 10; i++) {
    if (float(i) > depthLayers) break;
    float fi = float(i);
    float rotSpeed = (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (timeAng * 0.4 + fi * 0.3);
    vec2 ruv = rot2D(rotSpeed) * uv;

    float r = (fi * 0.08 * ringScale) * (1.0 + pulse * 0.15);
    float dPoly = sdPoly(ruv, r, sym);
    float dCircle = abs(length(ruv) - r);
    float shape = min(dPoly, dCircle);

    // Sharp laser beam wire
    float beam = 0.0025 / (shape + 0.0035);
    
    // Harmonic hue rotation across layers
    float h = fract(hueShift + fi * 0.12 + timeAng * 0.08);
    vec3 cRGB = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + h));
    cRGB = mix(cRGB, laserColor.rgb, 0.6);

    col += cRGB * beam * wireGlow * (0.8 + 0.4 * audioHigh);
  }

  // Central sacred gem star
  float centerStar = 0.003 / (length(uv) + 0.02);
  col += laserColor.rgb * centerStar * (1.0 + pulse * 2.0);

  // Layer 3 overlay alpha calculation (MUST use max channel)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
