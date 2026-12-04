/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy pop festival overlay with 2.5D SDF hearts, stars, sparkles, and bokeh.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "pulseBpm", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "bokehIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.3, "MIN": -3.1415, "MAX": 3.1415 }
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

float sdfHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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

float sdfSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.55 * (1.0 - smoothstep(0.0, 0.45, abs(p.x - p.y)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  vec3 finalColor = vec3(0.0);

  // 1. Festive Floating Bokeh Bubbles
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    vec2 bp = vec2(sin(t * 0.8 + fi * 1.7) * 0.7, fract(fi * 0.23 + t * 0.25) * 2.0 - 1.0);
    float bDist = length(uv - bp);
    float bRadius = 0.08 + 0.05 * sin(fi * 3.1 + t);
    float bEdge = smoothstep(bRadius, bRadius * 0.4, bDist);
    vec3 bCol = hsv2rgb(vec3(fract(hueShift + fi * 0.15 + t * 0.1), 0.65, 0.9));
    finalColor += bCol * bEdge * (0.35 * bokehIntensity);
  }

  // 2. Center 2.5D Glossy Plump Heart
  float pulse = 1.0 + 0.12 * sin(t * pulseBpm * 4.0) + 0.06 * cos(t * pulseBpm * 8.0);
  vec2 hp = uv / (heartScale * pulse);
  hp.y += 0.08;
  hp.y = -hp.y;
  float dHeart = sdfHeart(hp * 2.2);
  
  if (dHeart < 0.15) {
    vec2 e = vec2(0.003, 0.0);
    vec3 n = normalize(vec3(sdfHeart((hp + e.xy) * 2.2) - sdfHeart((hp - e.xy) * 2.2),
                           sdfHeart((hp + e.yx) * 2.2) - sdfHeart((hp - e.yx) * 2.2),
                           0.12));
    vec3 lDir = normalize(vec3(cos(lightAngle), sin(lightAngle), 0.75));
    vec3 vDir = vec3(0.0, 0.0, 1.0);
    
    float diff = max(dot(n, lDir), 0.0);
    vec3 hDir = normalize(lDir + vDir);
    float spec = pow(max(dot(n, hDir), 0.0), 32.0) * glossIntensity;
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0) * 1.3;

    float body = smoothstep(0.01, -0.01, dHeart);
    vec3 baseGrad = hsv2rgb(vec3(fract(hueShift + 0.95 + hp.y * 0.35), 0.75, 1.0));
    vec3 candyShade = baseGrad * (0.55 + 0.45 * diff) + vec3(1.0, 0.9, 0.95) * spec + baseGrad * rim;
    finalColor = mix(finalColor, candyShade, body);
    finalColor += baseGrad * smoothstep(0.12, 0.0, dHeart) * 0.4 * glossIntensity;
  }

  // 3. Orbiting 2.5D Glossy Stars
  for (int s = 0; s < 3; s++) {
    float fs = float(s);
    float sAngle = t * 1.2 + fs * 2.094;
    vec2 spos = vec2(cos(sAngle), sin(sAngle)) * (0.55 + 0.08 * sin(t * 2.5 + fs));
    vec2 sp = uv - spos;
    sp = rot(t * 2.0 - fs) * sp;
    float dStar = sdfStar5(sp * 6.0, 0.5, 0.45);
    if (dStar < 0.05) {
      float sBody = smoothstep(0.01, -0.01, dStar);
      vec3 sCol = hsv2rgb(vec3(fract(hueShift + 0.15 + fs * 0.28), 0.8, 1.0));
      vec2 e = vec2(0.005, 0.0);
      vec3 sn = normalize(vec3(sdfStar5((sp + e.xy) * 6.0, 0.5, 0.45) - sdfStar5((sp - e.xy) * 6.0, 0.5, 0.45),
                              sdfStar5((sp + e.yx) * 6.0, 0.5, 0.45) - sdfStar5((sp - e.yx) * 6.0, 0.5, 0.45),
                              0.15));
      float sSpec = pow(max(dot(sn, normalize(vec3(0.5, 0.7, 0.8))), 0.0), 24.0) * glossIntensity;
      finalColor = mix(finalColor, sCol * 0.9 + vec3(1.0) * sSpec, sBody);
      finalColor += sCol * smoothstep(0.08, 0.0, dStar) * 0.5;
    }
  }

  // 4. Twinkling 4-point Diamond Sparkles
  for (int k = 0; k < 5; k++) {
    float fk = float(k);
    vec2 kp = vec2(sin(fk * 2.4 + t * 0.9) * 0.75, cos(fk * 3.1 + t * 0.8) * 0.75);
    vec2 kup = (uv - kp) * 9.0;
    kup = rot(sin(t * 3.0 + fk) * 0.5) * kup;
    float dSpark = sdfSparkle(kup);
    float sparkleAnim = 0.5 + 0.5 * sin(t * 6.0 + fk * 2.1);
    float spkMask = smoothstep(0.04, -0.01, dSpark) * sparkleAnim * sparkleDensity;
    vec3 spkCol = hsv2rgb(vec3(fract(hueShift + 0.55 + fk * 0.12), 0.4, 1.0));
    finalColor += (spkCol * 1.5 + vec3(0.4)) * spkMask;
  }

  // Tone map & Layer 3 additive-friendly alpha
  finalColor = clamp(finalColor, 0.0, 1.0);
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}