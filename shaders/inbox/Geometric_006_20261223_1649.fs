/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred Polygon Fractal Mandala Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "depthLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.007, "MIN": 0.002, "MAX": 0.02 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdPoly(vec2 p, float r, int n) {
  float an = 6.2831853 / float(n);
  float he = an * 0.5;
  float a = atan(p.y, p.x);
  a = mod(a + he, an) - he;
  p = length(p) * vec2(cos(a), sin(a));
  return p.x - r * cos(he);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beat = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.7 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3;

  vec3 col = vec3(0.0);
  int nSides = int(clamp(floor(symmetry), 3.0, 12.0));

  for (int i = 0; i < 8; i++) {
    if (float(i) >= depthLayers) continue;
    float fi = float(i);
    float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
    float rot = t * dir * (0.2 + fi * 0.1);
    
    float cr = cos(rot), sr = sin(rot);
    vec2 pRot = mat2(cr, -sr, sr, cr) * uv;
    
    float rad = (0.12 + fi * 0.08) * (1.0 + beat * 0.15);
    float d = abs(sdPoly(pRot, rad, nSides));
    
    float glow = (glowWidth * (1.0 + beat * 0.7)) / (d + 0.0018);
    float colorPhase = fi * 0.35 + t * 0.3 + hueShift * 6.2831853;
    vec3 layerCol = vec3(sin(colorPhase), sin(colorPhase + 2.094), sin(colorPhase + 4.188)) * 0.5 + 0.5;
    col += mix(layerCol, vec3(1.0), 0.25) * glow;
  }

  // Central sacred star flash
  float starDist = length(uv);
  col += vec3(0.9, 0.8, 1.0) * (0.008 / (starDist + 0.005)) * (0.6 + beat * 1.4);

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(0.9));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
