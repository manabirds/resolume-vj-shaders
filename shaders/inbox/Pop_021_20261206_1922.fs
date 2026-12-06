/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bright Pop Festival Candy & Jewels Main Visual Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bubbleIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.35 + (p.x * p.y * 3.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  // Dynamic dark gradient background with soft neon ribbons
  vec3 col = vec3(0.015, 0.01, 0.025);
  float bgWave = sin(uv.x * 2.5 + t * 0.8) * cos(uv.y * 2.0 - t * 0.5);
  col += hsv2rgb(vec3(fract(0.8 + bgWave * 0.2 + hueShift), 0.65, 0.12));

  // Floating Bokeh Bubbles
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    vec2 bPos = vec2(sin(t * 0.7 + fi * 1.5) * 0.7, fract(fi * 0.31 + t * 0.2) * 1.8 - 0.9);
    float bRad = 0.08 + sin(fi * 3.0) * 0.04;
    float bDist = length(uv - bPos);
    float bMask = smoothstep(bRad, bRad - 0.015, bDist);
    float bRing = smoothstep(0.02, 0.0, abs(bDist - bRad));
    vec3 bCol = hsv2rgb(vec3(fract(fi * 0.22 + hueShift), 0.75, 1.0));
    col += (bCol * bMask * 0.18 + bCol * bRing * 0.45) * bubbleIntensity;
  }

  // Central Pulsing Glossy Candy Heart (2.5D SDF Normal & Specular)
  float beat = sin(t * 3.14159) * 0.5 + 0.5;
  float hPulse = 1.0 + pow(beat, 4.0) * 0.12;
  vec2 hUv = uv / (heartScale * hPulse);
  hUv.y -= 0.12;
  float dHeart = sdHeart(hUv * 1.6);

  if (dHeart < 0.18) {
    // Reconstruct 2.5D normal for candy shine
    float z = sqrt(max(0.0, 0.0324 - dHeart * dHeart));
    vec2 eps = vec2(0.005, 0.0);
    vec2 grad = vec2(sdHeart((hUv + eps.xy) * 1.6) - sdHeart((hUv - eps.xy) * 1.6),
                     sdHeart((hUv + eps.yx) * 1.6) - sdHeart((hUv - eps.yx) * 1.6));
    vec3 N = normalize(vec3(grad, z * 2.2 + 0.001));
    vec3 L = normalize(vec3(sin(t) * 0.6, 0.8, 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 32.0) * glossiness;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    vec3 candyBase = hsv2rgb(vec3(fract(0.95 + uv.y * 0.2 + hueShift), 0.85, 0.95));
    vec3 heartCol = candyBase * (0.45 + 0.55 * diff) + vec3(1.0, 0.95, 0.98) * spec * 1.4 + vec3(1.0, 0.6, 0.9) * rim * 0.8;
    float hEdge = smoothstep(0.005, -0.005, dHeart);
    col = mix(col, heartCol, hEdge);
  }
  col += hsv2rgb(vec3(fract(0.95 + hueShift), 0.9, 1.0)) * exp(-max(0.0, dHeart) * 18.0) * 0.5 * glowIntensity;

  // Orbiting Crisp 5-point Jewels/Stars
  for (int j = 0; j < 4; j++) {
    float fj = float(j);
    float a = t * 0.9 + fj * 1.5708;
    vec2 sPos = vec2(cos(a) * 0.52, sin(a) * 0.38 + 0.05);
    vec2 sUv = uv - sPos;
    float ang = -t * 1.5 + fj;
    sUv = mat2(cos(ang), -sin(ang), sin(ang), cos(ang)) * sUv;
    float dStar = sdStar5(sUv * 6.0, 0.35, 0.42);
    float starMask = smoothstep(0.015, -0.015, dStar);
    vec3 starCol = hsv2rgb(vec3(fract(0.12 + fj * 0.25 + hueShift), 0.8, 1.0));
    float starGlow = exp(-max(0.0, dStar) * 12.0) * glowIntensity;
    col += starCol * (starMask * 0.85 + starGlow * 0.35);
  }

  // Twinkling Diamond Sparkles
  for (int k = 0; k < 6; k++) {
    float fk = float(k);
    vec2 spPos = vec2(sin(fk * 2.3 + t * 0.5) * 0.75, cos(fk * 3.7 - t * 0.6) * 0.45);
    float spScale = (0.5 + 0.5 * sin(t * 3.0 + fk * 1.7)) * sparkleDensity;
    vec2 spUv = (uv - spPos) * 12.0 / max(0.01, spScale);
    float dSp = sdSparkle(spUv);
    float spMask = smoothstep(0.05, -0.05, dSp);
    float spCore = exp(-length(spUv) * 2.5);
    vec3 spCol = hsv2rgb(vec3(fract(0.55 + fk * 0.15 + hueShift), 0.5, 1.0));
    col += spCol * (spMask * 0.9 + spCore * 1.2) * (spScale * 0.8);
  }

  // Rich tone mapping and contrast
  col = col / (1.0 + col * 0.35);
  col = pow(col, vec3(0.92));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}