/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  vec2 k1 = vec2(0.809016994375, -0.587785252292);
  vec2 k2 = vec2(-k1.x, k1.y);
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
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;
  float beatBounce = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (0.15 + 0.4 * audioBass);

  vec2 hUv = (uv - vec2(0.0, -0.05 + sin(tLoop) * 0.04)) / (heartSize * (1.0 + beatBounce));
  hUv.y = -hUv.y + 0.35;
  float dH = sdHeart(hUv);

  float eps = 0.008;
  float dHx = sdHeart(hUv + vec2(eps, 0.0));
  float dHy = sdHeart(hUv + vec2(0.0, eps));
  vec3 norm = normalize(vec3((dHx - dH) / eps, (dHy - dH) / eps, 0.35));
  vec3 lightDir = normalize(vec3(cos(tLoop) * 0.8, 0.8, 1.0));
  vec3 view = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + view);

  float spec = pow(max(dot(norm, halfV), 0.0), candyGloss);
  float rim = pow(1.0 - max(dot(norm, view), 0.0), 3.0);

  vec3 col = vec3(0.0);
  if (dH < 0.0) {
    vec3 base = mix(candyColor.rgb, vec3(1.0, 0.7, 0.9), rim * 0.7);
    col = base * (0.6 + 0.4 * max(dot(norm, lightDir), 0.0)) + vec3(1.0) * spec * 1.5;
  }
  col += candyColor.rgb * smoothstep(0.05, 0.0, abs(dH)) * 0.8 * glowIntensity;

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = tLoop + fi * 1.5707963;
    vec2 sPos = vec2(cos(ang) * 0.48, sin(ang * 2.0) * 0.28);
    vec2 sUv = uv - sPos;
    float starDist = sdStar5(sUv, 0.08 * sparkleDensity, 0.45);
    float starGlow = 0.005 / (abs(starDist) + 0.005);
    col += starColor.rgb * starGlow * glowIntensity * (0.5 + 0.5 * sin(tLoop * 2.0 + fi));
  }

  float crossSparkle = 0.0015 / (abs(uv.x) * abs(uv.y) + 0.0005) * smoothstep(0.4, 0.0, length(uv));
  col += vec3(1.0, 0.9, 0.7) * crossSparkle * 0.15;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
