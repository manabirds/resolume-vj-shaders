/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Plump 2.5D glossy candy hearts, crisp five-point stars, and sparkling diamond gems orbit in a buoyant spiral carousel with bright plastic specular highlights on pitch black.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "carouselRadius", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bokehGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699, -0.58778525);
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float bounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  vec3 col = vec3(0.0);

  const int NUM_ITEMS = 8;
  for (int i = 0; i < NUM_ITEMS; i++) {
    float fi = float(i);
    float ang = t + fi * (6.2831853 / float(NUM_ITEMS));
    float rad = carouselRadius + sin(t * 2.0 + fi) * 0.04;
    vec2 pos = vec2(cos(ang), sin(ang)) * rad;
    vec2 p = uv - pos;

    // Rotate object
    float itemRot = -ang * 1.5 + t;
    mat2 rMat = mat2(cos(itemRot), -sin(itemRot), sin(itemRot), cos(itemRot));
    vec2 q = rMat * p;

    float d = 0.0;
    float isHeart = mod(fi, 2.0);
    if (isHeart > 0.5) {
      d = (sdHeart((q * vec2(1.0, -1.0) + vec2(0.0, 0.03)) * 9.0)) / 9.0;
    } else {
      d = sdStar5(q, 0.09, 0.45);
    }

    // 2.5D plastic normal
    if (d < 0.02) {
      vec2 n2 = vec2(dFdx(d), dFdy(d));
      vec3 normal = normalize(vec3(-n2 * 20.0, 1.0 - smoothstep(0.0, -0.05, d)));
      vec3 lightDir = normalize(vec3(0.4, 0.6, 0.9));
      float diff = max(dot(normal, lightDir), 0.0);
      vec3 hVec = normalize(lightDir + vec3(0.0, 0.0, 1.0));
      float spec = pow(max(dot(normal, hVec), 0.0), 32.0) * glossiness;
      float rim = pow(1.0 - max(normal.z, 0.0), 2.5);

      vec3 baseCol = (isHeart > 0.5) ? vec3(1.0, 0.18, 0.45) : vec3(1.0, 0.88, 0.12);
      baseCol = mix(baseCol, vec3(0.1, 0.9, 0.95), fract(hueShift + fi * 0.15));
      col += (baseCol * (0.35 + diff * 0.65) + vec3(1.0) * spec + baseCol * rim * 0.8) * (1.0 + bounce * 0.35);
    }
    col += exp(-max(d, 0.0) * 35.0) * vec3(1.0, 0.3, 0.7) * bokehGlow * 0.15;
  }

  // Diamond twinkles in background
  for (int k = 0; k < 6; k++) {
    float fk = float(k);
    float pAng = fk * 1.047 + t * 0.3;
    vec2 sparkPos = vec2(cos(pAng), sin(pAng)) * (carouselRadius * 1.35);
    vec2 sp = uv - sparkPos;
    float sparkle = exp(-length(sp) * 45.0) * (sin(t * 4.0 + fk * 2.0) * 0.5 + 0.5);
    sparkle += exp(-abs(sp.x) * 120.0 - abs(sp.y) * 15.0) * 0.6;
    sparkle += exp(-abs(sp.y) * 120.0 - abs(sp.x) * 15.0) * 0.6;
    col += vec3(0.9, 0.95, 1.0) * sparkle * (0.5 + bounce * 0.5);
  }

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
