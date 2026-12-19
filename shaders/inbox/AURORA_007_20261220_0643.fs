/*{
  "DESCRIPTION": "[Layer4 / Main Loop] Anisotropic 2D FBM northern lights aurora curtains with emerald-cyan-violet-magenta cosine palette.",
  "CREDIT": "VJ Local Generator (AURORA)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "AURORA", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.79, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.34, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.02;
    a *= 0.5;
  }
  return v;
}

vec3 auroraPalette(float x) {
  vec3 a = vec3(0.22, 0.46, 0.54);
  vec3 b = vec3(0.32, 0.44, 0.42);
  vec3 c = vec3(0.85, 0.95, 0.75);
  vec3 d = vec3(0.55 + 0.19, 0.12, 0.36);
  return clamp(a + b * cos(6.28318 * (c * x + d)), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  // Deep polar night sky backdrop
  vec3 col = mix(vec3(0.01, 0.02, 0.06), vec3(0.04, 0.03, 0.11), clamp(uv.y + 0.5, 0.0, 1.0));

  // 4-layer constant loop of anisotropic aurora curtains
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float drift = t * (0.42 + fi * 0.14);
    float wave = sin(uv.x * (2.1 + fi * 0.65) + drift * 1.4 + fi * 1.7) * 0.14
               + (noise(vec2(uv.x * 2.0 + drift * 0.6, fi * 3.1)) - 0.5) * 0.18;
    float baseY = -0.35 + fi * 0.14 + wave * (1.0 + mid * 0.5);
    float dy = uv.y - baseY;

    // Vertically stretched anisotropic 2D FBM
    vec2 anisoUV = vec2(uv.x * uScale * (0.8 + fi * 0.28) + drift * 0.5, uv.y * 0.2 + fi * 1.37);
    float curtainNoise = fbm(anisoUV + vec2(0.0, -t * 0.25));
    float streaks = pow(clamp(curtainNoise * 1.35, 0.0, 1.0), 2.2);

    // Sharp luminous bottom edge + smooth exponential upward fade
    float bottomEdge = smoothstep(-0.04, 0.03, dy);
    float upwardFade = exp(-max(dy, 0.0) / max(0.08, uHeight * (0.85 + 0.2 * fi)));
    float lowerSpark = exp(-abs(dy) * 26.0) * 0.75;
    float mask = bottomEdge * upwardFade * streaks + lowerSpark * streaks * 0.65;

    vec3 cLayer = auroraPalette(clamp(dy / max(0.15, uHeight) * 0.65 + fi * 0.16, 0.0, 1.2));
    col += cLayer * mask * uIntensity * (0.52 + mid * 0.75);
  }

  // Subtle starfield dust in dark upper sky
  float st = step(0.992, hash21(floor(uv * 160.0)));
  col += vec3(0.7, 0.85, 1.0) * st * (0.35 + 0.45 * sin(TIME * 3.0 + uv.x * 40.0));

  col = col / (1.0 + col * 0.45);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
