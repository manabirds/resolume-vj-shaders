/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] }
  ]
}*/
float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.3535;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= scale;
  
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * bounce + audioBass * 0.4;
  
  vec2 hUV = uv - vec2(0.0, 0.08 + sin(tLoop) * 0.08);
  hUV /= (1.0 + beat * 0.3);
  hUV.y = -hUV.y + 0.2;
  
  float d = heartSDF(hUV);
  float eps = 0.01;
  vec2 grad = normalize(vec2(heartSDF(hUV + vec2(eps, 0.0)) - d, heartSDF(hUV + vec2(0.0, eps)) - d));
  vec3 n = normalize(vec3(grad, 0.6));
  
  vec3 lDir = normalize(vec3(cos(tLoop), sin(tLoop) * 0.5 + 0.5, 1.0));
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
  
  float mask = smoothstep(0.02, -0.02, d);
  vec3 candy = heartColor.rgb * (diff * 0.6 + 0.5) + vec3(spec * 0.9);
  
  vec2 spUV = fract(uv * 4.0 + vec2(0.0, tLoop * 0.2)) - 0.5;
  float star = max(abs(spUV.x) + abs(spUV.y) * 1.5, abs(spUV.x) * 1.5 + abs(spUV.y));
  float starGlow = 0.015 / (star + 0.02) * sparkleGlow;
  
  vec3 col = candy * mask;
  col += vec3(1.0, 0.8, 0.3) * starGlow * smoothstep(1.2, 0.2, length(uv));
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
