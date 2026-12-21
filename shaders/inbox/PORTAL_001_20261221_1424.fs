/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror neon polygonal portal receding into pitch black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdPoly(vec2 p, float r, float n) {
  float a = atan(p.x, p.y) + 3.14159265;
  float b = 6.2831853 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = shapeAudio(uAudioLow);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
  float sides = floor(uSides + 0.5);

  vec3 col = vec3(0.0);
  const int FRAMES = 12;
  for (int i = 0; i < FRAMES; i++) {
    float fi = float(i);
    float p = fract(fi / float(FRAMES) - tLoop);
    float scale = exp(-p * 3.5) * (1.0 + kick * 0.25);
    float rot = fi * uTwist * 0.2 + tLoop * 1.5;
    
    float cR = cos(rot), sR = sin(rot);
    vec2 pRot = mat2(cR, -sR, sR, cR) * uv;

    float d = abs(sdPoly(pRot, scale * 0.5, sides));
    float normW = d / max(fwidth(d), 1e-4);
    float stroke = clamp(1.0 - normW / (uFrameWidth * 200.0), 0.0, 1.0);
    float glow = (0.0015 * scale) / max(d * d + 0.0003, 1e-5);

    vec3 c = mix(vec3(0.05, 0.8, 1.0), vec3(0.7, 0.15, 0.95), fract(fi * 0.18 + tLoop));
    col += c * (stroke + glow) * smoothstep(0.02, 0.15, scale);
  }

  col = col / (col + vec3(1.0));
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
