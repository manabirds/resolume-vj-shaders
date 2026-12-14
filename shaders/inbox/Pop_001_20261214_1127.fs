/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "colorA", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "colorB", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  vec3 bg = mix(vec3(0.03, 0.02, 0.06), vec3(0.12, 0.05, 0.18), uv.y + 0.5);
  
  vec2 p = uv / (heartScale * (1.0 + beat * 0.18));
  p.y -= 0.15 + sin(loopAngle) * 0.08;
  
  float d = sdHeart(p * 1.5);
  float inHeart = step(d, 0.0);
  
  vec3 norm = vec3(0.0, 0.0, 1.0);
  float eps = 0.02;
  norm.x = (sdHeart((p + vec2(eps, 0.0)) * 1.5) - sdHeart((p - vec2(eps, 0.0)) * 1.5)) / (2.0 * eps);
  norm.y = (sdHeart((p + vec2(0.0, eps)) * 1.5) - sdHeart((p - vec2(0.0, eps)) * 1.5)) / (2.0 * eps);
  norm.z = sqrt(max(0.0, 1.0 - dot(norm.xy, norm.xy)));
  
  vec3 lDir = normalize(vec3(cos(loopAngle), 0.8, 1.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(norm, lDir), 0.0);
  float spec = pow(max(dot(norm, hDir), 0.0), 24.0) * glossiness;
  float rim = pow(1.0 - max(dot(norm, vDir), 0.0), 3.0);
  
  vec3 hCol = mix(colorA.rgb, colorB.rgb, 0.5 + 0.5 * sin(loopAngle + p.y * 2.0));
  if (hueShift > 0.001) {
    hCol = mix(hCol, hCol.gbr, hueShift);
  }
  
  vec3 candy = hCol * (diff * 0.6 + 0.4) + vec3(spec * 0.9) + rim * 0.5;
  
  vec2 starUV = fract(uv * 4.0 + vec2(cycle, -cycle * 0.5)) - 0.5;
  float star = smoothstep(0.12, 0.0, abs(starUV.x) * abs(starUV.y) * 12.0) * (0.6 + 0.4 * beat);
  
  vec3 col = mix(bg + star * vec3(1.0, 0.9, 0.4), candy, inHeart);
  col += smoothstep(0.03, 0.0, abs(d)) * vec3(1.0, 0.8, 0.9) * 0.8;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
