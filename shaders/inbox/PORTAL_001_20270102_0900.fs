/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Cascading polygonal neon frames twist progressively as they plunge down an infinite mirror portal toward a pitch-black vanishing throat.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float regularPolygonSDF(vec2 p, float r, float n) {
  float a = atan(p.x, p.y) + PI / n;
  float b = 6.28318530718 / n;
  return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioKick = shapeAudio(uAudioLow);

  vec3 col = vec3(0.0);
  float sides = floor(uSides);

  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float depth = fract(fi / 12.0 - t * 0.4);
    float scale = exp((1.0 - depth) * 2.8) * 0.06 * (1.0 + 0.3 * audioKick);
    if (scale < 0.01 || scale > 2.5) continue;

    float angle = depth * uTwist * 4.0 + t * 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 rp = rot * uv;

    float d = abs(regularPolygonSDF(rp, scale, sides));
    float glow = uFrameWidth / max(d, 0.0008);
    float core = smoothstep(uFrameWidth * 0.4, 0.0, d);

    float fade = smoothstep(0.0, 0.15, depth) * smoothstep(1.0, 0.7, depth);
    float hue = fract(depth * 0.4 + hueShift + t * 0.2);
    vec3 frameCol = 0.5 + 0.5 * cos(6.28318 * (hue + vec3(0.0, 0.33, 0.67)));

    col += (frameCol * glow + vec3(1.0) * core) * fade;
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
