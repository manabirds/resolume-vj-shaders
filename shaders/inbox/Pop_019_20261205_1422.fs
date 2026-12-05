/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Festival Candy Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "elementScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "heartBounce", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 palette(float t) {
  return 0.55 + 0.45 * cos(6.28318 * (vec3(1.0, 0.7, 0.4) * t + vec3(0.0, 0.33, 0.67) + hueShift));
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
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

float sdDiamondSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.18;
}

vec2 rot(vec2 p, float a) {
  float c = cos(a), s = sin(a);
  return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  vec3 col = vec3(0.0);

  // 1. Glossy Center Heart with 2.5D lighting
  float beat = sin(t * 3.5) * 0.08 * heartBounce + sin(t * 7.0) * 0.02 * heartBounce;
  vec2 hp = uv / (elementScale * 0.85 + beat);
  hp.y += 0.08;
  hp.y = -hp.y;
  float dH = sdHeart(hp);
  if (dH < 0.0) {
    float depth = sqrt(max(0.0, 1.0 - pow(dH * 3.5, 2.0)));
    vec2 eps = vec2(0.015, 0.0);
    vec3 n = normalize(vec3(
      sdHeart(hp + eps.xy) - sdHeart(hp - eps.xy),
      sdHeart(hp + eps.yx) - sdHeart(hp - eps.yx),
      depth * 0.4
    ));
    vec3 lightDir = normalize(vec3(0.4, -0.6, 0.8));
    float diff = max(dot(n, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfV = normalize(lightDir + viewDir);
    float spec = pow(max(dot(n, halfV), 0.0), 32.0) * glossiness;
    float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 2.5) * 0.8;

    vec3 baseCol = palette(0.1 + sin(t * 0.5) * 0.2);
    vec3 heartCol = baseCol * (0.45 + 0.65 * diff) + vec3(1.0) * spec + vec3(1.0, 0.6, 0.8) * rim;
    col = max(col, heartCol);
  } else {
    col += palette(0.15) * (0.012 * glowWidth) / (dH + 0.02);
  }

  // 2. Orbiting 5-Point Pop Stars
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = t * 0.9 + fi * 1.57079;
    float rad = 0.58 + sin(t * 1.5 + fi) * 0.08;
    vec2 sp = uv - vec2(cos(angle), sin(angle) * 0.8) * rad;
    sp = rot(sp, -t * 2.0 + fi * 0.5);
    float dStar = sdStar5(sp, 0.12 * elementScale, 0.48);
    if (dStar < 0.0) {
      float specS = pow(clamp(1.0 + dStar * 8.0, 0.0, 1.0), 4.0) * glossiness;
      vec3 sCol = palette(fi * 0.25 + 0.5) + vec3(1.0) * specS;
      col = max(col, sCol);
    } else {
      col += palette(fi * 0.25 + 0.5) * (0.004 * glowWidth) / (dStar + 0.015);
    }
  }

  // 3. Twinkling 4-Point Diamond Sparkles
  for (int j = 0; j < 5; j++) {
    float fj = float(j);
    float phase = t * 1.8 + fj * 1.256;
    float sz = max(0.0, sin(phase)) * sparkleIntensity;
    if (sz > 0.05) {
      vec2 dPos = vec2(sin(fj * 2.4 + t * 0.4) * 0.75, cos(fj * 3.1 - t * 0.3) * 0.55);
      vec2 dp = rot(uv - dPos, t * 1.2 + fj);
      float dDia = sdDiamondSparkle(dp / (0.65 * sz));
      if (dDia < 0.0) {
        col = max(col, vec3(1.0) + palette(fj * 0.2) * 0.4);
      } else {
        col += vec3(0.9, 0.95, 1.0) * (0.003 * sz) / (dDia + 0.02);
      }
    }
  }

  // 4. Floating Pastel Bokeh Bubbles
  if (bubbleDensity > 0.05) {
    for (int k = 0; k < 6; k++) {
      float fk = float(k);
      float by = mod(-t * 0.4 + fk * 0.35, 1.6) - 0.8;
      float bx = sin(fk * 1.7 + t * 0.8) * 0.7;
      vec2 bp = uv - vec2(bx, by);
      float r = 0.045 + 0.02 * sin(fk * 3.0);
      float len = length(bp);
      float ring = smoothstep(r + 0.008, r, len) * smoothstep(r - 0.016, r, len);
      float innerGlow = smoothstep(r, 0.0, len) * 0.35;
      vec3 bCol = palette(fk * 0.17 + t * 0.1);
      col += (bCol * ring * 1.5 + bCol * innerGlow) * bubbleDensity;
    }
  }

  // Tone-mapping to prevent whiteout while keeping highlights vibrant
  col = col / (1.0 + col * 0.25);

  // Layer 3 overlay alpha rule
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}