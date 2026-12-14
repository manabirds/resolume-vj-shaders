/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.55, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.18 * (1.0 / (max(p.x, p.y) * 4.0 + 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  // Plump central bouncing Heart
  vec2 hUV = uv / (heartScale * (1.0 + beat * 0.18));
  hUV.y -= 0.15;
  float dH = sdHeart(hUV);

  // 2.5D Candy Specular & Fresnel on Heart
  vec2 eps = vec2(0.005, 0.0);
  vec3 n = normalize(vec3(sdHeart(hUV + eps.xy) - sdHeart(hUV - eps.xy), sdHeart(hUV + eps.yx) - sdHeart(hUV - eps.yx), 0.15));
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop) * 0.5 + 0.5, 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);

  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, halfV), 0.0, 1.0), 32.0);
  float rim = pow(1.0 - clamp(dot(n, viewDir), 0.0, 1.0), 2.5);

  float heartMask = smoothstep(0.01, 0.0, dH);
  vec3 candyCol = heartColor.rgb * (diff * 0.6 + 0.4) + vec3(spec * 1.3) + rim * vec3(1.0, 0.7, 0.9);

  // Twinkling Diamond Sparkles in orbit
  float stars = 0.0;
  for(int i = 0; i < 4; i++) {
    float f = float(i) * 1.570796;
    vec2 starPos = vec2(cos(tLoop + f), sin(tLoop + f)) * (0.42 + 0.05 * sin(tLoop * 2.0 + f));
    stars += smoothstep(0.015, 0.0, sdStar4(uv - starPos)) * (0.6 + 0.4 * sin(tLoop * 4.0 + f));
  }

  vec3 finalCol = heartMask * candyCol;
  finalCol += stars * starColor.rgb * sparkleGlow * 1.4;

  // Strict Layer 3 Add/Screen alpha compatibility
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
