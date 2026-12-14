/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.3, 1.0] }
  ]
}*/
// Exact Cardioid Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Plump bouncing center heart
  vec2 hUv = uv;
  hUv.y += 0.08 + sin(t * 2.0) * 0.05;
  float scale = heartSize * (1.0 + beat * 0.15);
  hUv /= scale;
  
  // Orient heart upright
  hUv.y = -hUv.y + 0.3;
  float d = sdHeart(hUv);
  
  // 2.5D Candy lighting normal approximation
  vec3 n = normalize(vec3(d * 4.0, clamp(hUv.y, -1.0, 1.0) * 0.5, 0.65));
  vec3 lightDir = normalize(vec3(sin(t) * 0.7, -0.6, 0.8));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * specularGlow;
  
  // Candy heart coloring
  vec3 col = vec3(0.0);
  if (d <= 0.0) {
    vec3 base = candyColor.rgb * (diff * 0.6 + 0.45) + vec3(spec);
    col = base + vec3(0.2, 0.1, 0.3) * (1.0 - abs(d));
  }
  
  // Twinkling 4-point diamond sparkles
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float spT = t + fi * 1.0471975;
    vec2 spPos = vec2(sin(spT * 1.5 + fi) * 0.7, cos(spT * 1.3 + fi * 2.0) * 0.45);
    vec2 sUv = abs(uv - spPos);
    float spark = 0.003 / (sUv.x * sUv.y + 0.0008);
    float pulse = 0.5 + 0.5 * sin(spT * 4.0);
    col += sparkleColor.rgb * spark * pulse * sparkleDensity * 0.25;
  }
  
  // Outer rim glow
  float rim = 0.01 / (abs(d) + 0.02) * (d > 0.0 ? 1.0 : 0.0);
  col += candyColor.rgb * rim * 0.4;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
