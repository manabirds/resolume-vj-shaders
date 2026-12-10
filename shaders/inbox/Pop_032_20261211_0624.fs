/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.5, "MAX": 6.0 },
    { "NAME": "bounceHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "popPink", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.65, 1.0] },
    { "NAME": "popYellow", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.15, 1.0] },
    { "NAME": "popCyan", "TYPE": "color", "DEFAULT": [0.1, 0.95, 1.0, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994, -0.587785252);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-0.587785252, 0.809016994) - vec2(0.0, -r);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.35;

  vec3 col = vec3(0.0);
  vec2 heartP = (uv - vec2(0.0, sin(loopT) * bounceHeight * 0.5)) * candyScale;
  heartP.y += 0.35;

  // Central Glossy 2.5D Candy Heart
  float dHeart = sdHeart(heartP);
  if (dHeart < 0.15) {
    float z = sqrt(max(0.0, 0.15 * 0.15 - dHeart * dHeart));
    vec2 eps = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(sdHeart(heartP + eps.xy) - sdHeart(heartP - eps.xy), sdHeart(heartP + eps.yx) - sdHeart(heartP - eps.yx), z * 2.0));
    vec3 light = normalize(vec3(cos(loopT), 0.8, 1.2));
    float diff = max(dot(n, light), 0.0);
    float spec = pow(max(dot(reflect(-light, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);
    col = popPink.rgb * (0.6 + 0.5 * diff) + vec3(1.0) * spec * 1.2 + popYellow.rgb * rim * 0.7;
  }
  col += popPink.rgb * (0.015 / (abs(dHeart) + 0.01)) * glowIntensity * 0.5;

  // Bouncing Orbiting Stars & Sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = loopT + fi * 1.5707963;
    vec2 starPos = vec2(cos(angle) * 0.7, sin(angle) * 0.45);
    float dStar = sdStar5(uv - starPos, 0.12 * (1.0 + beat * 0.3), 0.45);
    float starGlow = 0.008 / (max(dStar, 0.0) + 0.012);
    vec3 sCol = (i % 2 == 0) ? popYellow.rgb : popCyan.rgb;
    col += sCol * starGlow * glowIntensity * 0.4;
  }

  // 4-Point Diamond Sparkles
  vec2 spP = fract(uv * 4.0 + vec2(loopProgress, -loopProgress)) - 0.5;
  float sparkle = 0.002 / (abs(spP.x * spP.y) + 0.002) * exp(-length(spP) * 8.0);
  col += vec3(1.0, 0.95, 0.8) * sparkle * glowIntensity * 0.3;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
