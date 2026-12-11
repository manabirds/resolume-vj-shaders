/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.7 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
// Exact cardioid / plump heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-point diamond sparkle
float sdSparkle(vec2 p) {
  p = abs(p);
  return (p.x + p.y) - 0.25 * max(0.0, 1.0 - length(p) * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float bounce = sin(t * 2.0) * 0.06 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.1 + audioBass * 0.15;
  vec2 hUV = (uv - vec2(0.0, bounce + 0.05)) / (heartScale + bounce * 0.3);
  hUV.y = -hUV.y; // Flip right side up
  
  float dH = sdHeart(hUV * 1.8);
  
  // 2.5D Candy Normals & Specular
  vec2 eps = vec2(0.01, 0.0);
  vec3 n = normalize(vec3(
    (sdHeart((hUV + eps.xy) * 1.8) - dH),
    -(sdHeart((hUV + eps.yx) * 1.8) - dH),
    0.45
  ));
  
  vec3 l = normalize(vec3(0.5, 0.8, 0.7));
  vec3 v = vec3(0.0, 0.0, 1.0);
  float spec = pow(max(dot(reflect(-l, n), v), 0.0), 30.0) * candyGloss;
  float rim = pow(1.0 - max(dot(n, v), 0.0), 2.5);
  
  vec3 cCol = candyColor.rgb;
  if (hueShift > 0.01) {
    cCol = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift));
  }
  
  // Plump glossy heart body
  vec3 heartRGB = (cCol * 0.8 + rim * 0.4 + spec) * smoothstep(0.02, -0.02, dH);
  
  // Orbiting 4-point diamond sparkles
  vec3 sparkleRGB = vec3(0.0);
  for (float i = 0.0; i < 8.0; i += 1.0) {
    if (i >= sparkleCount) break;
    float ang = (i / sparkleCount) * 6.2831853 + t;
    float rad = 0.6 + 0.12 * sin(t * 3.0 + i);
    vec2 spUV = uv - vec2(cos(ang), sin(ang)) * rad;
    float sD = sdSparkle(spUV * 8.0);
    float spIntensity = 0.008 / (abs(sD) + 0.004);
    sparkleRGB += vec3(1.0, 0.9, 0.5) * spIntensity * (0.3 + 0.7 * sin(t * 4.0 + i));
  }
  
  // Pure black negative space for Layer 3 Add/Screen overlay
  vec3 col = heartRGB + sparkleRGB * 0.25;
  
  // Layer 3 Rule: max-channel alpha to keep saturated lights vivid
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
