/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "starScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.6, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.1, 1.0] }
  ]
}*/
float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star5SDF(vec2 p, float r) {
  vec2 k1 = vec2(0.809016994375, -0.587785252292);
  vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = vec2(-0.587785252292, 0.809016994375) * r;
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float bounce = abs(sin(t * 2.0)) * 0.15 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.1;
  
  vec3 col = vec3(0.03, 0.02, 0.05); // deep stage dark back
  
  // Orbiting Candies
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = t + fi * 1.5707963;
    vec2 pos = vec2(cos(angle), sin(angle)) * (0.45 + sin(t + fi) * 0.1);
    vec2 pHeart = (uv - pos);
    pHeart.y -= bounce;
    pHeart *= 2.8;
    
    float dH = heartSDF(pHeart);
    if (dH < 0.0) {
      // 2.5D normal
      vec3 N = normalize(vec3(pHeart.x, pHeart.y - 0.3, 0.4));
      vec3 L = normalize(vec3(cos(t), sin(t), 0.8));
      float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * candyGloss;
      float rim = pow(1.0 - max(N.z, 0.0), 2.5);
      vec3 hCol = heartColor.rgb + spec + rim * 0.5;
      col = mix(col, hCol, smoothstep(0.01, -0.01, dH));
    }
  }
  
  // Center Glossy Star
  vec2 pStar = uv;
  pStar.y += bounce * 0.5;
  float dStar = star5SDF(pStar, 0.32 + bounce * 0.1);
  if (dStar < 0.0) {
    vec3 N = normalize(vec3(pStar.x, pStar.y, 0.35));
    vec3 L = normalize(vec3(-cos(t), -sin(t), 0.9));
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 40.0) * candyGloss * 1.3;
    vec3 sCol = starColor.rgb * 1.1 + spec + 0.3 * vec3(1.0, 0.9, 0.6);
    col = mix(col, sCol, smoothstep(0.01, -0.01, dStar));
  }
  
  // Twinkling Diamond sparkles
  for (int j = 0; j < 6; j++) {
    float fj = float(j);
    float sparkT = t * 2.0 + fj * 1.047;
    vec2 spPos = vec2(sin(sparkT * 0.7 + fj), cos(sparkT * 0.8 - fj)) * 0.7;
    float sparkSize = abs(sin(sparkT * 1.5)) * 0.08;
    vec2 spUV = abs(uv - spPos);
    float crossGlow = (0.003 / (spUV.x + 0.003)) * (0.003 / (spUV.y + 0.003)) * sparkSize * 80.0;
    col += vec3(1.0, 0.95, 0.7) * clamp(crossGlow, 0.0, 1.2);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
