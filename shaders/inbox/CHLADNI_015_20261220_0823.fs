/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 2D Chladni Resonance Filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= (uScale * 2.0);

  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  vec2 rot = vec2(cos(t), sin(t));

  float a = rot.x;
  float b = rot.y;

  float n = uModeN + 0.3 * sin(t * 2.0);
  float m = uModeM + 0.3 * cos(t * 2.0);

  float f = a * sin(n * PI * uv.x) * sin(m * PI * uv.y) + b * sin(m * PI * uv.x) * sin(n * PI * uv.y);

  float dfdx = a * n * PI * cos(n * PI * uv.x) * sin(m * PI * uv.y) + b * m * PI * cos(m * PI * uv.x) * sin(n * PI * uv.y);
  float dfdy = a * m * PI * sin(n * PI * uv.x) * cos(m * PI * uv.y) + b * n * PI * sin(m * PI * uv.x) * cos(n * PI * uv.y);
  vec2 grad = vec2(dfdx, dfdy);

  float d = abs(f) / max(length(grad), 0.0001);
  float audioBoost = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5) * 1.5;
  float lineW = uLineWidth * (1.0 + audioBoost * 0.5);

  float core = smoothstep(lineW, 0.0, d);
  float glow = exp(-d * (18.0 / max(lineW, 0.005))) * glowIntensity;
  float intensity = core + glow * 0.8;

  float mask = smoothstep(2.0, 1.2, length(uv));
  intensity *= mask;

  vec3 baseCol = hsv2rgb(vec3(fract(0.55 + hueShift + length(uv) * 0.1), 0.8, 1.0));
  vec3 col = baseCol * intensity;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.01, 0.06, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
