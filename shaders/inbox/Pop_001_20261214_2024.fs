/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Pop 3D Hearts & Stars Visual Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "bounceStrength", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.35 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0, 1);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  float beatBounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (bounceStrength + 0.1 * audioBass);

  // Plump central bouncing 3D Candy Heart
  vec2 hUV = uv / heartScale;
  hUV.y -= -0.15 + beatBounce * 0.5;
  hUV.y *= -1.0; // Invert to face upwards
  float dH = sdHeart(hUV * 2.2);
  float heartMask = smoothstep(0.02, -0.02, dH);

  // 2.5D SDF Normal for candy gloss
  vec2 eps = vec2(0.01, 0.0);
  vec3 nHeart = normalize(vec3(sdHeart((hUV + eps.xy) * 2.2) - sdHeart((hUV - eps.xy) * 2.2),
                               sdHeart((hUV + eps.yx) * 2.2) - sdHeart((hUV - eps.yx) * 2.2),
                               0.15));
  vec3 lightDir = normalize(vec3(cLoop.x * 0.7, cLoop.y * 0.7 + 0.5, 0.8));
  float spec = pow(max(dot(reflect(-lightDir, nHeart), vec3(0.0, 0.0, 1.0)), 0.0), glossiness);
  float rim = pow(1.0 - max(dot(nHeart, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);

  vec3 candyCol = vec3(1.0, 0.25, 0.6) * (0.8 + 0.4 * nHeart.y) + vec3(1.0, 0.8, 0.9) * (spec * 1.5) + vec3(1.0, 0.5, 0.8) * (rim * 0.8);

  // Orbiting crisp stars & twinkling 4-point sparkles
  vec3 starsCol = vec3(0.0);
  for(int i = 0; i < 5; i++) {
    float fi = float(i);
    float aOrb = fi * (6.2831853 / 5.0) + loopT * 1.5;
    vec2 sPos = vec2(cos(aOrb), sin(aOrb)) * (0.55 + 0.05 * sin(loopT * 3.0 + fi));
    float dStar = sdStar5(uv - sPos, 0.09, 0.45);
    float sMask = smoothstep(0.01, -0.01, dStar);
    vec3 sCol = 0.5 + 0.5 * cos(vec3(0.1, 0.5, 0.8) + fi * 0.8 + hueShift * 6.2831853);
    starsCol += sCol * sMask * (1.2 + 0.4 * audioHigh);
  }

  // Twinkling cross diamonds
  vec2 spUV = fract(uv * sparkleCount + vec2(cLoop.x, cLoop.y) * 0.5) - 0.5;
  float sparkle = pow(max(1.0 - (abs(spUV.x) + abs(spUV.y)) * 4.0, 0.0), 3.0) * pow(0.5 + 0.5 * sin(loopT * 4.0 + uv.x * 10.0), 4.0);

  vec3 bgGlow = vec3(0.12, 0.03, 0.15) + vec3(1.0, 0.4, 0.8) * (0.02 / (abs(dH) + 0.04));
  vec3 finalCol = bgGlow * (1.0 - heartMask) + candyCol * heartMask + starsCol + vec3(1.0, 1.0, 0.8) * sparkle;

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
