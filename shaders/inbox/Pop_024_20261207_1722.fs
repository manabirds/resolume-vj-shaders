/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Festival 2.5D Candy Hearts & Stars Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "starTwinkle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.75, 1.0] }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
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

float sdDiamond(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

vec3 renderGlossySDF(float d, float r, vec3 baseCol, vec2 p, vec2 lightDir) {
  if (d > 0.05) return vec3(0.0);
  float h = sqrt(max(0.0, r * r - max(0.0, d + r) * max(0.0, d + r)));
  vec2 grad = normalize(p + vec2(1e-4));
  vec3 n = normalize(vec3(grad * (d + r) / r, h / r));
  vec3 l = normalize(vec3(lightDir, 0.75));
  vec3 v = vec3(0.0, 0.0, 1.0);
  float diff = clamp(dot(n, l) * 0.6 + 0.4, 0.0, 1.0);
  vec3 hvec = normalize(l + v);
  float spec = pow(clamp(dot(n, hvec), 0.0, 1.0), 24.0) * candyGloss;
  float rim = pow(1.0 - clamp(dot(n, v), 0.0, 1.0), 3.0) * 0.8;
  float alphaMask = smoothstep(0.02, -0.01, d);
  vec3 col = (baseCol * diff + vec3(1.0, 0.95, 0.9) * spec + baseCol * rim) * alphaMask;
  col += baseCol * smoothstep(0.12, 0.0, abs(d)) * 0.45;
  return col;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 finalColor = vec3(0.0);
  vec2 lightDir = normalize(vec2(cos(t * 1.5), sin(t * 1.5) + 0.5));

  // Orbiting Candies & Stars
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float a = fi * 1.2566 + t * 0.4;
    float rad = (0.42 + 0.05 * sin(t * 2.0 + fi)) * scale;
    vec2 pos = vec2(cos(a), sin(a) * 0.85) * rad;
    vec2 lp = (uv - pos) * rot(-a * 0.5 + sin(t + fi) * 0.5) / scale;
    
    vec3 shapeCol = hsv2rgb(vec3(fract(hueShift + fi * 0.2 + 0.1), 0.75, 1.0));
    if (mod(fi, 2.0) < 1.0) {
      // Heart
      lp = lp * 3.2 + vec2(0.0, 0.25);
      float dH = sdHeart(lp) - 0.15;
      finalColor += renderGlossySDF(dH, 0.35, shapeCol, lp, lightDir);
    } else {
      // 5-point Star
      lp = lp * 3.5;
      float dS = sdStar5(lp, 0.5, 0.45) - 0.08;
      finalColor += renderGlossySDF(dS, 0.3, shapeCol, lp, lightDir);
    }
  }

  // Central Pulsing Hero Heart
  {
    vec2 pC = uv * (2.8 - beatPulse * 0.35) / scale;
    pC.y += 0.2 + sin(t * 1.8) * 0.04;
    float dMain = sdHeart(pC) - 0.22;
    vec3 heartColor = mix(accentColor.rgb, hsv2rgb(vec3(fract(hueShift + 0.95), 0.8, 1.0)), 0.35);
    finalColor += renderGlossySDF(dMain, 0.45, heartColor, pC, lightDir);
  }

  // Twinkling 4-Point Diamond Sparkles
  for (int j = 0; j < 6; j++) {
    float fj = float(j);
    vec2 spPos = vec2(sin(fj * 2.3 + t * 0.7) * 0.75, cos(fj * 3.7 + t * 0.9) * 0.45) * scale;
    vec2 spP = (uv - spPos) * rot(t * (1.2 + fj * 0.2));
    float dD = sdDiamond(spP, 0.07);
    float tw = (0.5 + 0.5 * sin(t * 4.0 + fj * 2.0)) * starTwinkle;
    float flare = 0.015 / (abs(spP.x * spP.y) + 0.002) * tw;
    vec3 sparkCol = hsv2rgb(vec3(fract(hueShift + fj * 0.16), 0.5, 1.0));
    finalColor += sparkCol * clamp(flare * 0.12, 0.0, 1.0);
    finalColor += renderGlossySDF(dD, 0.06, sparkCol, spP, lightDir) * tw;
  }

  // Pastel Bokeh Bubbles
  if (bubbleDensity > 0.05) {
    for (int k = 0; k < 7; k++) {
      float fk = float(k);
      vec2 bPos = vec2(fract(sin(fk * 12.5) * 43.1) - 0.5, fract(cos(fk * 8.2) * 59.3) - 0.5) * 1.8;
      bPos.y = mod(bPos.y + t * 0.35 * (0.8 + 0.4 * sin(fk)), 1.6) - 0.8;
      float distB = length(uv - bPos);
      float bRad = 0.06 + 0.04 * sin(fk * 1.5 + t);
      float bubble = smoothstep(bRad, bRad * 0.7, distB) - smoothstep(bRad * 0.7, 0.0, distB) * 0.7;
      vec3 bCol = hsv2rgb(vec3(fract(hueShift + fk * 0.14 + 0.5), 0.65, 0.9));
      finalColor += bCol * bubble * 0.6 * bubbleDensity;
    }
  }

  // High-contrast clean black balance & soft bloom clamp
  finalColor = clamp(finalColor, 0.0, 1.3);
  finalColor = pow(finalColor, vec3(1.1));

  // Layer 3 Crisp Max-Channel Alpha
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}