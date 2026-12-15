/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Candy Heart and Sparkle Pop Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bounceStrength", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.25, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float star4SDF(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.4 * audioBass);

  vec2 heartPos = uv - vec2(0.0, sin(loopTheta) * 0.08 + beat * bounceStrength * 0.15 + 0.1);
  float scale = heartSize * (1.0 + beat * 0.2);
  vec2 hUv = heartPos / scale;
  hUv.y = -hUv.y;

  float dHeart = heartSDF(hUv);
  vec3 col = vec3(0.0);

  if (dHeart < 0.0) {
    vec2 eps = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(heartSDF(hUv + eps) - heartSDF(hUv - eps),
                            heartSDF(hUv + eps.yx) - heartSDF(hUv - eps.yx),
                            0.12));
    vec3 lightDir = normalize(vec3(cos(loopTheta) * 0.5, 0.7, 0.6));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    float rim = pow(1.0 - max(n.z, 0.0), 2.5);

    col = heartColor.rgb * (0.45 + 0.55 * diff) + vec3(1.0) * spec * 0.6 + rim * sparkleColor.rgb * 0.5;
  } else {
    float halo = smoothstep(0.12, 0.0, dHeart);
    col += heartColor.rgb * halo * glowIntensity * 0.5;
  }

  for(float i = 0.0; i < 4.0; i += 1.0) {
    float a = i * 1.5707963 + loopTheta * 0.5;
    vec2 spPos = uv - vec2(cos(a), sin(a)) * (0.65 + 0.05 * sin(loopTheta * 2.0 + i));
    float dStar = star4SDF(spPos, 0.09 + beat * 0.03);
    float starGlow = 0.015 / (max(dStar, 0.0) + 0.02);
    col += sparkleColor.rgb * starGlow * glowIntensity * 0.3;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
