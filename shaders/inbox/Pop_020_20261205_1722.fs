/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "elementScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "heartPulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounceTwist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdfHeart(vec2 p, float s) {
  p /= s;
  p.y += 0.3;
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return (length(p - vec2(0.25, 0.75)) - 0.3535) * s;
  }
  return (sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y)) * s;
}

float sdfStar5(vec2 p, float r, float rf) {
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

float sdfSparkle(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  vec3 finalColor = vec3(0.0);
  vec2 pBase = uv / max(elementScale, 0.2);

  // Orbiting Candies & Stars
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = t * 0.9 + fi * 1.57079;
    float rad = 0.45 + 0.1 * sin(t * 1.5 + fi * 2.0);
    vec2 pos = vec2(cos(angle), sin(angle) * 0.75) * rad;
    vec2 pStar = rot(t * 1.2 + fi) * (pBase - pos);
    float dStar = sdfStar5(pStar, 0.08, 0.45);

    if (dStar < 0.0) {
      float h = sqrt(max(0.0, 0.08 * 0.08 - dot(pStar, pStar)));
      vec3 n = normalize(vec3(-pStar, h + 0.001));
      vec3 lightDir = normalize(vec3(0.5, 0.6, 1.0));
      float diff = max(dot(n, lightDir), 0.0);
      float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * glossiness;
      vec3 starCol = hsv2rgb(vec3(fract(hueShift + fi * 0.25 + 0.15), 0.85, 1.0));
      finalColor += starCol * (diff * 0.8 + 0.3) + vec3(spec * 1.2);
    }
    finalColor += hsv2rgb(vec3(fract(hueShift + fi * 0.25 + 0.15), 0.8, 1.0)) * 0.015 / (abs(dStar) + 0.03) * glowIntensity;
  }

  // Center Plump Heart
  float pulse = 1.0 + 0.12 * sin(t * 4.0) * heartPulse + 0.05 * sin(t * 8.0) * heartPulse;
  float twist = sin(t * 2.0) * 0.2 * bounceTwist;
  vec2 pHeart = rot(twist) * (pBase - vec2(0.0, sin(t * 2.5) * 0.04));
  float dH = sdfHeart(pHeart, 0.26 * pulse);

  if (dH < 0.0) {
    float h = sqrt(max(0.0, 0.07 - dH * dH * 2.5));
    vec2 eps = vec2(0.003, 0.0);
    float dx = (sdfHeart(pHeart + eps.xy, 0.26 * pulse) - sdfHeart(pHeart - eps.xy, 0.26 * pulse));
    float dy = (sdfHeart(pHeart + eps.yx, 0.26 * pulse) - sdfHeart(pHeart - eps.yx, 0.26 * pulse));
    vec3 n = normalize(vec3(-dx, -dy, 0.03));
    vec3 lightDir = normalize(vec3(sin(t), cos(t * 0.7), 1.2));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * glossiness;
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);
    vec3 heartCol = hsv2rgb(vec3(fract(hueShift + 0.95), 0.9, 1.0));
    finalColor = mix(finalColor, heartCol * (diff * 0.7 + 0.4) + vec3(spec * 1.4) + vec3(0.9, 0.4, 0.7) * rim * 0.8, 1.0);
  }
  finalColor += hsv2rgb(vec3(fract(hueShift + 0.95), 0.9, 1.0)) * 0.025 / (abs(dH) + 0.04) * glowIntensity;

  // Twinkling Diamond Sparkles
  for (int j = 0; j < 5; j++) {
    float fj = float(j);
    float sparkT = t * 1.5 + fj * 1.256;
    vec2 spPos = vec2(sin(sparkT * 0.8 + fj) * 0.65, cos(sparkT * 0.6 + fj * 2.0) * 0.45);
    float spSize = (0.04 + 0.03 * sin(sparkT * 3.0)) * sparkleCount;
    if (spSize > 0.005) {
      float dSp = sdfSparkle(rot(sparkT * 1.5) * (pBase - spPos), spSize);
      float sparkGlow = 0.005 / (max(dSp, 0.0) + 0.015);
      vec3 spCol = hsv2rgb(vec3(fract(hueShift + fj * 0.18 + 0.5), 0.5, 1.0));
      finalColor += (spCol + vec3(0.6)) * sparkGlow * glowIntensity;
    }
  }

  // Layer 3 Clean Black & High-Contrast Alpha
  vec3 outRgb = clamp(finalColor, 0.0, 1.0);
  float alpha = clamp(max(outRgb.r, max(outRgb.g, outRgb.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(outRgb, alpha);
}