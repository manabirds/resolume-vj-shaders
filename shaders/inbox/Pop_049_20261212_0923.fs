/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "candyScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bounceHeight", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.2 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994, -0.587785252);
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  float bounce = sin(t * 2.0) * bounceHeight + beat * 0.05 + audioBass * 0.04;

  vec2 pHeart = (uv - vec2(0.0, bounce + 0.06)) / candyScale;
  pHeart.y = -pHeart.y * 1.1 + 0.15;
  float dHeart = (length(pHeart) > 0.0) ? (sdHeart(pHeart * 2.5) * 0.4) : 0.0;

  vec2 pStar = uv - vec2(cos(t) * 0.38, sin(t) * 0.28);
  float starRot = t * 1.5;
  mat2 rot = mat2(cos(starRot), -sin(starRot), sin(starRot), cos(starRot));
  float dStar = sdStar5(rot * pStar, 0.12, 0.45);

  float d = min(dHeart, dStar);
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    min(sdHeart((pHeart + eps.xy) * 2.5) * 0.4, sdStar5(rot * (pStar + eps.xy), 0.12, 0.45)) - d,
    min(sdHeart((pHeart + eps.yx) * 2.5) * 0.4, sdStar5(rot * (pStar + eps.yx), 0.12, 0.45)) - d,
    0.02
  ));

  vec3 l = normalize(vec3(cos(t) * 0.5, sin(t) * 0.5, 0.7));
  vec3 v = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(l + v);
  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(n, h), 0.0), specularGloss);
  float rim = pow(1.0 - max(dot(n, v), 0.0), 2.5);

  float edge = smoothstep(0.015, 0.0, d);
  vec3 candyCol = hsv2rgb(vec3(fract(0.92 + hueShift + (d == dStar ? 0.35 : 0.0)), 0.85, 1.0));
  vec3 lit = candyCol * (diff * 0.7 + 0.35) + vec3(1.0) * spec * 1.3 + vec3(1.0, 0.8, 0.9) * rim * 1.2;

  float glow = (0.012 / (abs(d) + 0.012)) * sparkleGlow;
  vec3 col = lit * edge + candyCol * glow * 1.2;
  col = col / (1.0 + col * 0.25);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
