/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp incandescent nodal filaments crystallize along zero-amplitude contours of a 2D Chladni acoustic plate, morphing fluidly between resonant harmonic eigenmodes on pitch black.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;

  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioKick = shapeAudio(uAudioSub);

  float n = uModeN + 0.5 * sin(t);
  float m = uModeM + 0.5 * cos(t);
  float a = cos(t * 0.5) + audioKick * 0.4;
  float b = sin(t * 0.5);

  vec2 p = uv * PI;
  float f = a * sin(n * p.x) * sin(m * p.y) + b * sin(m * p.x) * sin(n * p.y);

  float dfdx = PI * (a * n * cos(n * p.x) * sin(m * p.y) + b * m * cos(m * p.x) * sin(n * p.y));
  float dfdy = PI * (a * m * sin(n * p.x) * cos(m * p.y) + b * n * sin(m * p.x) * cos(n * p.y));
  vec2 grad = vec2(dfdx, dfdy);

  float dist = abs(f) / max(length(grad), 0.0001);
  float w = uLineWidth * (1.0 + audioKick * 0.5);
  float lineIntensity = exp(-dist * dist / (2.0 * w * w));
  float core = smoothstep(w * 0.5, 0.0, dist);

  vec3 baseCol = hsv2rgb(vec3(fract(0.55 + hueShift + 0.1 * sin(t)), 0.75, 1.0));
  vec3 col = baseCol * lineIntensity * 1.5 + vec3(1.0) * core * (0.8 + 0.4 * audioKick);

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(luma * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
