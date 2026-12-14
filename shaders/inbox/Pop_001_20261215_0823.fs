/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartBounce", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.65, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.15;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * heartBounce + audioBass * 0.5;

  vec3 col = vec3(0.0);

  // Plump central glossy candy heart
  vec2 hUV = (uv - vec2(0.0, -0.05 + sin(t) * 0.08)) * (2.8 - beat * 0.4);
  hUV.y = -hUV.y; // Flip upright
  float dH = sdHeart(hUV);

  if (dH < 0.0) {
    // 2.5D normal on heart surface
    vec2 eps = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(sdHeart(hUV + eps.xy) - dH, -(sdHeart(hUV + eps.yx) - dH), 0.06));
    vec3 lDir = normalize(vec3(0.3, 0.6, 0.7));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * candyGloss;
    col += heartColor.rgb * (0.6 + 0.5 * diff) + vec3(1.0) * spec * 1.2;
  }
  col += heartColor.rgb * (0.015 / (abs(dH) + 0.01)) * sparkleGlow;

  // Twinkling stars in background
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float a = fi * 1.047 + t;
    vec2 starPos = vec2(cos(a), sin(a)) * (0.42 + 0.08 * sin(t * 2.0 + fi));
    vec2 sUV = uv - starPos;
    float dS = max(abs(sUV.x * 0.866 + sUV.y * 0.5), abs(sUV.x * 0.5 - sUV.y * 0.866));
    float sparkle = (0.003 / (abs(dS) + 0.006)) * sparkleGlow;
    col += starColor.rgb * sparkle;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
