/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Thin glowing eigenmode contours bend across a gently curved virtual plate, leaping crisply between standing-wave harmonic ratios as vibrating nodal lines dissolve into pure black space.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float subBoost = shapeAudio(uAudioSub) * 2.0 + shapeAudio(audioBass) * 1.5;

  vec2 p = uv * uScale * 2.0;
  p.y += (p.x * p.x) * 0.15;
  p.x *= 1.0 + p.y * 0.1;

  if (abs(p.x) > 1.35 || abs(p.y) > 1.35) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float n = floor(uModeN) + 0.5 * sin(t);
  float m = floor(uModeM) + 0.5 * cos(t * 1.3);
  float a = cos(t * 1.5 + subBoost * 0.5);
  float b = sin(t * 1.1);

  float fn = a * sin(n * PI * p.x) * sin(m * PI * p.y) + b * sin(m * PI * p.x) * sin(n * PI * p.y);
  vec2 grad = vec2(
    a * n * PI * cos(n * PI * p.x) * sin(m * PI * p.y) + b * m * PI * cos(m * PI * p.x) * sin(n * PI * p.y),
    a * m * PI * sin(n * PI * p.x) * cos(m * PI * p.y) + b * n * PI * sin(m * PI * p.x) * cos(n * PI * p.y)
  );

  float dist = abs(fn) / max(length(grad), 0.0001);
  float lineThick = uLineWidth * (1.0 + subBoost * 0.6);
  float lineIntensity = exp(-dist * dist / (lineThick * lineThick * 0.5));
  float borderMask = smoothstep(1.35, 1.25, max(abs(p.x), abs(p.y)));

  vec3 tint = mix(vec3(0.0, 0.9, 1.0), vec3(0.85, 0.95, 1.0), 0.5 + 0.5 * sin(p.x * 4.0 + t));
  vec3 col = tint * lineIntensity * borderMask;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
