/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Recursive kaleidoscopic folding builds a soaring geometric wireframe lattice along an axial depth shaft, exposing razor glowing polyhedral edges and floating vertex nodes hovering in pure pitch darkness.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFoldScale", "TYPE": "float", "DEFAULT": 1.45, "MIN": 1.1, "MAX": 2.2 },
    { "NAME": "uWireGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uIterations", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
mat2 rot2D(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.4;
  
  vec3 p = vec3(uv * (2.2 - kick * 0.3), sin(t * 0.5) * 0.5);
  float scale = 1.0;
  float nodeAccum = 0.0;
  
  const int MAX_IT = 6;
  int it = int(clamp(uIterations, 2.0, 6.0));
  for (int i = 0; i < MAX_IT; i++) {
    if (i >= it) continue;
    p.xy = abs(p.xy) - vec2(0.35, 0.35);
    p.xy *= rot2D(0.45 + t * 0.25);
    p.yz *= rot2D(0.35);
    p *= uFoldScale;
    scale *= uFoldScale;
    nodeAccum += exp(-length(p) * 2.5) / scale;
  }
  
  float edgeDist = min(abs(p.x), min(abs(p.y), abs(p.z))) / scale;
  float wire = 0.003 / (edgeDist + 0.002) * uWireGlow;
  
  vec3 col = primaryColor.rgb * wire + vec3(1.0, 0.4, 0.7) * (nodeAccum * 3.5);
  col += vec3(sin(t + uv.y * 6.0 + hueShift * 6.28) * 0.2);
  
  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
