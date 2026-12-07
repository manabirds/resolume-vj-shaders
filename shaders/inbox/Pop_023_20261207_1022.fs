/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy & Star Festival Overlay",
  "CREDIT": "Pop VJ Specialist",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bubbleSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "pulseBop", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.6, "MIN": -3.1415, "MAX": 3.1415 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Exact heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 5-point Star SDF
float sdStar5(in vec2 p, in float r, in float rf) {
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

// 4-point Diamond Sparkle SDF
float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y - 0.28) * 0.7071;
}

vec3 renderGlossyShape(float d, vec2 p, vec3 baseCol, vec2 lDir, float r) {
  float shape = smoothstep(0.02, -0.02, d);
  if (shape <= 0.001) return vec3(0.0);
  // 2.5D pseudo-normal
  float h = sqrt(max(0.0, 1.0 - clamp(d / -r, 0.0, 1.0)));
  vec2 grad = normalize(p + vec2(0.0001));
  vec3 N = normalize(vec3(grad * (1.0 - h), h + 0.3));
  vec3 L = normalize(vec3(lDir, 0.75));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);

  float diff = clamp(dot(N, L) * 0.5 + 0.5, 0.0, 1.0);
  float spec = pow(clamp(dot(N, H), 0.0, 1.0), 32.0) * glossIntensity;
  float rim = pow(1.0 - clamp(dot(N, V), 0.0, 1.0), 2.5) * 0.8;

  vec3 col = baseCol * (diff + 0.35) + spec * vec3(1.0, 0.96, 0.98) * 1.5 + rim * baseCol * 1.2;
  return col * shape;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  vec3 finalColor = vec3(0.0);
  vec2 lDir = vec2(cos(lightAngle), sin(lightAngle));

  // 1. Vibrant Floating Pastel / Neon Bokeh Bubbles
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float bTime = t * (0.6 + fi * 0.12) + fi * 1.8;
    vec2 bPos = vec2(sin(bTime * 0.8 + fi) * 0.7 * bubbleSpread, fract(bTime * 0.25) * 2.2 - 1.1);
    float bSize = 0.08 + sin(fi * 3.1) * 0.04;
    float bDist = length(uv - bPos) - bSize;
    float bGlow = smoothstep(bSize * 0.8, -0.01, bDist);
    float ring = exp(-abs(bDist) * 35.0);
    vec3 bCol = hsv2rgb(vec3(fract(hueShift + fi * 0.16 + t * 0.05), 0.75, 1.0));
    finalColor += (bCol * bGlow * 0.5 + ring * bCol * 0.9) * (0.7 + 0.3 * sin(t * 3.0 + fi));
  }

  // 2. Central Bouncing Glossy Heart
  float bop = sin(t * 4.0) * 0.08 * pulseBop;
  float hSize = (0.55 + bop) * heartScale;
  vec2 hUv = (uv - vec2(0.0, -0.06 + bop * 0.5)) / hSize;
  hUv.y += 0.38;
  float dH = sdHeart(hUv * 1.8) * hSize * 0.55;
  vec3 heartCol = hsv2rgb(vec3(fract(hueShift + 0.96 + sin(t * 0.5) * 0.05), 0.85, 1.0));
  finalColor += renderGlossyShape(dH, hUv, heartCol, lDir, 0.45);
  finalColor += exp(-max(0.0, dH) * 12.0) * heartCol * 0.45; // Soft heart bloom

  // 3. Orbiting 3D Candy Stars
  for (int j = 0; j < 4; j++) {
    float fj = float(j);
    float ang = t * 1.2 + fj * 1.5708;
    float sRad = 0.52 + sin(t * 2.0 + fj) * 0.08;
    vec2 sPos = vec2(cos(ang), sin(ang) * 0.75) * sRad;
    vec2 sUv = uv - sPos;
    float sRot = t * 1.5 - fj;
    sUv = vec2(sUv.x * cos(sRot) - sUv.y * sin(sRot), sUv.x * sin(sRot) + sUv.y * cos(sRot));
    float dStar = sdStar5(sUv, 0.14, 0.45);
    vec3 starCol = hsv2rgb(vec3(fract(hueShift + 0.15 + fj * 0.25), 0.8, 1.0));
    finalColor += renderGlossyShape(dStar, sUv, starCol, lDir, 0.12);
    finalColor += exp(-max(0.0, dStar) * 20.0) * starCol * 0.4;
  }

  // 4. Twinkling Diamond Sparkles
  for (int k = 0; k < 6; k++) {
    float fk = float(k);
    vec2 spPos = vec2(sin(fk * 2.7 + t * 0.7) * 0.8, cos(fk * 4.3 + t * 0.9) * 0.5);
    vec2 spUv = uv - spPos;
    float spRot = t * 2.5 + fk;
    spUv = vec2(spUv.x * cos(spRot) - spUv.y * sin(spRot), spUv.x * sin(spRot) + spUv.y * cos(spRot));
    float dSp = sdSparkle(spUv * (4.5 / sparkleDensity));
    float tw = pow(sin(t * 5.0 + fk * 1.7) * 0.5 + 0.5, 3.0);
    float spLight = smoothstep(0.05, 0.0, dSp) * tw * 1.6;
    vec3 spCol = hsv2rgb(vec3(fract(hueShift + fk * 0.18), 0.4, 1.0));
    finalColor += spLight * (spCol + vec3(0.6));
  }

  // High-contrast soft clamp for clean additive layering
  finalColor = clamp(finalColor, 0.0, 1.5);
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}