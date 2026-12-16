/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyPink", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] },
    { "NAME": "candyYellow", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.1, 1.0] }
  ]
}*/
// Exact Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-Point Diamond Sparkle
float sdSparkle(vec2 p, float size) {
  p = abs(p);
  return (p.x + p.y) - size;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Bouncing heart center with pulse
  vec2 hUv = uv / (heartScale * (1.0 + beat * 0.25));
  hUv.y += 0.25 + sin(t) * 0.08;
  float dHeart = sdHeart(hUv * 1.6);

  // 2.5D glossy candy surface normals
  vec2 eps = vec2(0.006, 0.0);
  float nx = sdHeart((hUv + eps.xy) * 1.6) - sdHeart((hUv - eps.xy) * 1.6);
  float ny = sdHeart((hUv + eps.yx) * 1.6) - sdHeart((hUv - eps.yx) * 1.6);
  vec3 norm = normalize(vec3(nx, ny, 0.08));

  // Glossy lighting
  vec3 lightDir = normalize(vec3(cos(t), 1.2, 0.8));
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(norm, halfV), 0.0), 32.0) * glossiness;
  float rim = pow(1.0 - max(dot(norm, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);

  // Candy heart coloring
  vec3 heartColor = mix(candyPink.rgb, candyYellow.rgb, 0.3 + 0.3 * sin(t));
  vec3 col = (heartColor * (diff * 0.6 + 0.5) + spec + rim * 0.5) * step(dHeart, 0.0);

  // Twinkling floating sparkles
  for (float i = 0.0; i < 4.0; i += 1.0) {
    float aSp = i * 1.5707963 + t * 0.5;
    vec2 spPos = vec2(cos(aSp), sin(aSp)) * (0.55 + 0.1 * sin(t * 2.0 + i));
    float spD = sdSparkle(uv - spPos, 0.035);
    float spGlow = (0.004 / (abs(spD) + 0.003)) * sparkleGlow * (0.5 + 0.5 * sin(t * 3.0 + i));
    col += candyYellow.rgb * spGlow;
  }

  // Layer 3 alpha rule
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
