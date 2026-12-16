/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "shapeSize", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.6 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 36.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Exact Cardioid Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// Crisp 5-pointed star SDF
float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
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
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  vec3 col = vec3(0.0);
  
  // Central Plump Glossy Heart with rhythmic beat bobbing
  float heartScale = shapeSize * (1.0 + 0.15 * sin(t * 2.0) + audioBass * 0.25);
  vec2 heartP = (uv - vec2(0.0, tCirc.y * 0.04 + 0.05)) / heartScale;
  heartP.y = -heartP.y; // Standard orientation
  float dHeart = sdHeart(heartP);
  
  // 2.5D normal & candy specular lighting
  vec2 eps = vec2(0.02, 0.0);
  vec3 heartN = normalize(vec3(sdHeart(heartP + eps.xy) - sdHeart(heartP - eps.xy),
                               sdHeart(heartP + eps.yx) - sdHeart(heartP - eps.yx), 0.08));
  
  vec3 lightDir = normalize(vec3(tCirc.x * 0.7, tCirc.y * 0.7, 0.9));
  vec3 halfVec = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float heartSpec = pow(max(dot(heartN, halfVec), 0.0), specularPower);
  
  if (dHeart < 0.05) {
    float mask = smoothstep(0.05, -0.01, dHeart);
    vec3 pinkCandy = vec3(1.0, 0.2, 0.55);
    col += (pinkCandy * (max(dot(heartN, lightDir), 0.0) * 0.7 + 0.5) + vec3(heartSpec) * candyGloss) * mask;
  }
  
  // Orbiting glossy pastel stars
  float totalStars = floor(sparkleCount);
  for(float i = 0.0; i < 12.0; i++) {
    if(i >= totalStars) break;
    float angle = i * (6.2831853 / totalStars) + t;
    vec2 starPos = vec2(cos(angle), sin(angle)) * (shapeSize * 1.6 + 0.05 * sin(t * 3.0 + i));
    vec2 sP = uv - starPos;
    float dStar = sdStar5(sP / (shapeSize * 0.35), 0.35, 0.5);
    
    float starGlow = 0.003 / (max(dStar, 0.0) + 0.008);
    vec3 starColor = 0.5 + 0.5 * cos(i + vec3(0.0, 2.0, 4.0) + hueShift * 6.28);
    col += starColor * starGlow * (0.6 + audioHigh * 0.6);
  }
  
  // Twinkling diamond sparkles in foreground
  float diamond = 0.002 / (abs(uv.x * uv.y) + 0.004) * exp(-length(uv) * 3.0);
  col += vec3(1.0, 0.9, 0.6) * diamond * (0.8 + 0.5 * tCirc.x);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
