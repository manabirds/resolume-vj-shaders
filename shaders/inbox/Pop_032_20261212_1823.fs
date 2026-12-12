/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Candy Heart Sparkle",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 50.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.70710678;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  vec2 hUv = uv / (heartScale * (0.8 + beatPulse * 0.25));
  hUv.y -= 0.15;
  float dH = sdHeart(hUv * 1.8);

  vec3 n = normalize(vec3(-dFdx(dH), -dFdy(dH), 0.08));
  vec3 lightDir = normalize(vec3(cos(t), sin(t) * 0.5 + 0.5, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 hVec = normalize(lightDir + viewDir);

  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, hVec), 0.0), glossiness) * 1.5;
  float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0) * 0.8;

  float heartMask = smoothstep(0.02, -0.02, dH);
  vec3 hCol = candyColor.rgb * (diff * 0.8 + 0.4) + vec3(1.0) * spec + vec3(1.0, 0.7, 0.9) * rim;

  float sparkles = 0.0;
  float nSp = floor(sparkleCount);
  for (float i = 0.0; i < 16.0; i++) {
    if (i >= nSp) break;
    float ang = (i / nSp) * 6.2831853 + t * 0.5;
    float dist = 0.45 + sin(i * 3.7 + t * 2.0) * 0.15;
    vec2 sPos = vec2(cos(ang), sin(ang)) * dist;
    float sD = sdStar4(uv - sPos, 0.05 + 0.03 * sin(i * 2.1 + t * 4.0));
    sparkles += smoothstep(0.015, -0.005, sD);
  }

  vec3 finalCol = hCol * heartMask + vec3(1.0, 0.95, 0.6) * sparkles * glowIntensity;
  if (hueShift > 0.0) {
    finalCol = mix(finalCol, finalCol.brg, hueShift);
  }
  finalCol = clamp(finalCol, 0.0, 1.0);

  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
