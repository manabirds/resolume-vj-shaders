/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing polar rose-curve lotus mandala with wide negative space.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = shapeAudio(uAudioLow);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;

  float r = length(uv);
  float th = atan(uv.y, uv.x);

  vec3 col = vec3(0.0);
  const int MAX_L = 5;
  for (int i = 0; i < MAX_L; i++) {
    if (float(i) >= uLayers) break;
    float fi = float(i);
    float spd = (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) * (0.6 + fi * 0.2);
    float rot = th + t * spd;
    float radius = (0.2 + fi * 0.08) * (1.0 + kick * 0.3);
    
    float roseR = radius * abs(cos(uPetals * rot));
    float d = abs(r - roseR);
    float lineW = d / max(fwidth(d), 1e-4);
    float stroke = clamp(1.0 - lineW * 0.45, 0.0, 1.0);
    float glow = uGlow / max(d * d + 0.0004, 1e-5);

    vec3 c = 0.5 + 0.5 * cos(vec3(0.0, 0.6, 1.2) + fi * 0.7 + t * 0.2);
    col += c * (stroke * 1.5 + glow);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
