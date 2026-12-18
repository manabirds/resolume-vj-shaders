/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.5, "MAX": 3.5 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bubbleCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.55, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.4, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass + 0.25);

  vec2 hp = uv * heartScale;
  hp.y += 0.2 + sin(loopAngle) * 0.05;
  hp *= (1.0 - beat * 0.15);

  float dH = sdHeart(hp);
  float eps = 0.01;
  vec2 n2 = vec2(sdHeart(hp + vec2(eps, 0.0)) - sdHeart(hp - vec2(eps, 0.0)),
                 sdHeart(hp + vec2(0.0, eps)) - sdHeart(hp - vec2(0.0, eps)));
  vec3 norm = normalize(vec3(n2, 0.2));
  vec3 lightDir = normalize(vec3(cos(loopAngle), 0.8, 0.8));
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  float heartMask = smoothstep(0.02, 0.0, dH);

  vec3 hCol = heartColor.rgb * (0.6 + 0.4 * norm.y) + vec3(spec * 1.2);
  vec3 finalColor = hCol * heartMask;

  vec2 sp1 = uv - vec2(0.45 * cos(loopAngle), 0.35 * sin(loopAngle));
  float dS1 = sdStar4(sp1, 0.15);
  float sGlow1 = (0.01 / (max(abs(dS1), 0.001) + 0.01)) * sparkleGlow;

  vec2 sp2 = uv - vec2(-0.4 * sin(loopAngle * 1.5), -0.3 * cos(loopAngle * 1.5));
  float dS2 = sdStar4(sp2, 0.12);
  float sGlow2 = (0.008 / (max(abs(dS2), 0.001) + 0.008)) * sparkleGlow;

  finalColor += sparkleColor.rgb * (sGlow1 + sGlow2);
  if (hueShift > 0.01) finalColor = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + finalColor.r);

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
