/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bubbleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "hueBase", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star4SDF(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.70710678;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * bounce + audioBass * 0.2;

  vec3 col = vec3(0.0);

  // Central Plump Candy Heart
  vec2 hUv = uv / (0.45 * heartSize * (1.0 + beat * 0.25));
  hUv.y -= 0.15;
  float dH = heartSDF(hUv * 2.2);
  
  if (dH < 0.05) {
    // 2.5D normal & specular lighting
    float h = 0.01;
    vec3 n = normalize(vec3(
      heartSDF((hUv + vec2(h, 0.0)) * 2.2) - dH,
      heartSDF((hUv + vec2(0.0, h)) * 2.2) - dH,
      0.15
    ));
    vec3 lDir = normalize(vec3(cos(t) * 0.6, sin(t) * 0.6, 0.8));
    vec3 hDir = normalize(lDir + vec3(0.0, 0.0, 1.0));
    float spec = pow(max(dot(n, hDir), 0.0), 32.0);
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.0);
    
    vec3 candyPink = mix(vec3(1.0, 0.2, 0.55), vec3(1.0, 0.8, 0.95), rim * 0.7);
    col = candyPink + vec3(1.0) * spec * 1.2;
  }

  // Twinkling floating 4-point diamond stars
  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= bubbleCount) break;
    float angle = i * (6.2831853 / bubbleCount) + t * 0.3;
    float dist = 0.35 + sin(i * 3.7 + t) * 0.12;
    vec2 pos = vec2(cos(angle), sin(angle)) * dist;
    
    float dStar = abs(star4SDF(uv - pos, 0.04));
    float sparkle = 0.002 / (dStar + 0.004);
    vec3 sCol = mix(vec3(1.0, 0.9, 0.3), vec3(0.3, 0.95, 1.0), fract(hueBase + i * 0.2));
    col += sCol * sparkle * sparkleGlow * (0.7 + beat);
  }

  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
