/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "depthScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "lightMotion", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float mapScene(vec2 p, float t) {
  p = abs(p);
  float b1 = max(p.x - 0.7, p.y - 0.45);
  vec2 q = p - vec2(0.35, 0.25);
  q = mat2(cos(t), -sin(t), sin(t), cos(t)) * q;
  float b2 = max(abs(q.x) - 0.2, abs(q.y) - 0.2);
  float pillars = abs(mod(p.x + 0.1, 0.25) - 0.125) - 0.03;
  return min(min(b1, b2), pillars);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.6 + audioBass * 0.5;

  vec2 p = uv * (1.6 / depthScale);
  float d = mapScene(p, t);

  // Calculate 2.5D normal
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(mapScene(p + eps.xy, t) - mapScene(p - eps.xy, t), mapScene(p + eps.yx, t) - mapScene(p - eps.yx, t), 0.02));

  // Orbiting light source
  vec3 lightPos = vec3(cos(t * lightMotion) * 0.8, sin(t * lightMotion) * 0.6, 0.45);
  vec3 lDir = normalize(lightPos - vec3(p, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(lDir + vDir);

  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, h), 0.0), 32.0 / metallicRoughness);

  // Base gunmetal brutalist finish
  vec3 metalCol = vec3(0.12, 0.13, 0.15) * diff + vec3(0.7, 0.75, 0.8) * spec * 0.6;

  // Neon structural rim lighting
  float edge = 1.0 - smoothstep(0.0, 0.025, abs(d));
  vec3 glowCol = accentColor.rgb * edge * rimGlow * (1.2 + beat);

  vec3 finalCol = metalCol + glowCol;

  // Industrial laser grid accents
  float gridLine = smoothstep(0.02, 0.0, abs(fract(p.y * 6.0) - 0.5));
  finalCol += accentColor.rgb * gridLine * 0.15 * diff;

  gl_FragColor = vec4(finalCol, 1.0);
}
