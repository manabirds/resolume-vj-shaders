/*{
  "DESCRIPTION": "HILBERT v3 - Luminous recursive Hilbert-inspired space-filling labyrinth with traveling signal pulses",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HILBERT", "Geometric", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 4.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.32, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * 1.15;

  float pathId = 0.0;
  float scale = 1.0;
  float dLine = 10.0;
  int order = int(clamp(uOrder, 2.0, 4.0));

  for (int i = 0; i < 4; i++) {
    if (i >= order) break;
    scale *= 2.0;
    vec2 q = p * scale;
    vec2 cell = fract(q) - 0.5;
    vec2 idx = floor(q);

    float qId = 0.0;
    if (idx.x < 0.0 && idx.y < 0.0) qId = 0.0;
    else if (idx.x < 0.0 && idx.y >= 0.0) qId = 1.0;
    else if (idx.x >= 0.0 && idx.y >= 0.0) qId = 2.0;
    else qId = 3.0;
    pathId = pathId * 4.0 + qId;

    float dA = length(vec2(abs(cell.x) - 0.25, max(0.0, abs(cell.y) - 0.25)));
    float dB = length(vec2(max(0.0, abs(cell.x) - 0.25), cell.y - (mod(idx.x + idx.y, 2.0) < 0.5 ? 0.25 : -0.25)));
    float localD = min(dA, dB) / scale;
    dLine = min(dLine, localD);

    vec2 nextP = cell;
    if (idx.x < 0.0 && idx.y < 0.0) nextP = vec2(cell.y, cell.x);
    else if (idx.x >= 0.0 && idx.y < 0.0) nextP = vec2(-cell.y, -cell.x);
    p = nextP;
  }

  float normId = fract(pathId * 0.0625);
  float pulse = 0.45 + 0.55 * pow(0.5 + 0.5 * sin(normId * 6.28318 * 2.0 - t * 3.0 + length(uv) * 2.0), 3.0);
  float wire = exp(-dLine * 68.0) + exp(-dLine * 16.0) * 0.3;
  vec3 col = pal(normId * 0.8 + t * 0.09 + length(uv) * 0.2) * wire * (0.65 + 0.9 * pulse);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
