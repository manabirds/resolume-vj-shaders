/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A single unbroken recursive Hilbert fractal circuit illuminates sequentially as a bright leading energy pulse traces its continuous labyrinthine corners over pitch black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  vec2 p = uv + vec2(0.5);

  float kick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.25 + 0.15 * sin(TIME * 2.5)), 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);

  if (p.x >= 0.0 && p.x <= 1.0 && p.y >= 0.0 && p.y <= 1.0) {
    int order = int(clamp(floor(uOrder), 3.0, 5.0));
    float n = pow(2.0, float(order));
    vec2 gridP = p * n;
    vec2 cell = floor(gridP);
    vec2 f = fract(gridP) - 0.5;

    float d = 0.0;
    float s = n * 0.5;
    vec2 q = cell;
    for (int k = 0; k < 5; k++) {
      if (k >= order) break;
      float rx = step(s, q.x);
      float ry = step(s, q.y);
      d += s * s * ((3.0 * rx) ^ int(ry));
      if (ry == 0.0) {
        if (rx == 1.0) {
          q = vec2(s - 1.0) - q;
        }
        q = q.yx;
      }
      q = mod(q, s);
      s *= 0.5;
    }
    float totalD = d / (n * n);

    float segDist = min(abs(f.x), abs(f.y));
    float fw = max(fwidth(segDist), 1e-4);
    float lineEdge = smoothstep(uLineWidth * n, (uLineWidth - fw) * n, segDist);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float pulse = fract(totalD * uPulseCount - t);
    float spark = exp(-pow(pulse * 12.0, 2.0)) * (1.5 + 2.0 * kick);

    vec3 baseCol = mix(vec3(0.05, 0.4, 0.9), vec3(0.1, 0.9, 1.0), sin(totalD * 6.2831853) * 0.5 + 0.5);
    col = (baseCol * lineEdge + vec3(1.0, 0.98, 0.9) * spark) * (lineEdge + exp(-segDist * 20.0) * uGlow);
  }

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
