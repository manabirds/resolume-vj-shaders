/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "metalReflect", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "accentLaser", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "wireframe", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  vec2 symUv = vec2(abs(uv.x), uv.y);
  float slide = sin(t) * 0.18;
  
  vec2 pMonolith1 = symUv - vec2(0.45 + slide, 0.0);
  float d1 = boxSDF(pMonolith1, vec2(pillarWidth * 0.7, 0.85));
  
  vec2 pMonolith2 = symUv - vec2(0.85 - slide * 0.5, 0.0);
  float d2 = boxSDF(pMonolith2, vec2(pillarWidth * 0.5, 0.7));
  
  float dTruss = abs(mod(symUv.y + sin(t) * 0.2, 0.12) - 0.06) - 0.015;
  float trussMask = step(symUv.x, 0.55);
  float dStruct = min(d1, d2);
  
  vec2 eps = vec2(0.003, 0.0);
  float h = 0.04 / (0.04 + max(0.0, dStruct));
  vec3 n = normalize(vec3(
    (0.04 / (0.04 + max(0.0, boxSDF(vec2(abs(uv.x + eps.x), uv.y) - vec2(0.45 + slide, 0.0), vec2(pillarWidth * 0.7, 0.85)))) - h),
    (0.04 / (0.04 + max(0.0, boxSDF(vec2(abs(uv.x), uv.y + eps.y) - vec2(0.45 + slide, 0.0), vec2(pillarWidth * 0.7, 0.85)))) - h),
    0.18
  ));
  
  vec3 lPos = vec3(cos(t * 2.0) * 0.6, 0.5, 0.7);
  vec3 lDir = normalize(lPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), metalReflect);
  float rim = 1.0 - max(dot(n, vDir), 0.0);
  
  vec3 steel = vec3(0.18, 0.20, 0.24) * (diff + 0.1) + vec3(0.85, 0.9, 0.95) * spec * 0.8;
  
  float edge1 = wireframe / (abs(d1) + wireframe);
  float edge2 = wireframe / (abs(d2) + wireframe);
  vec3 laserCol = mix(vec3(1.0, 0.15, 0.05), vec3(0.0, 0.9, 1.0), fract(hueShift));
  
  vec3 col = steel * step(0.0, -dStruct);
  col += rim * vec3(0.3, 0.4, 0.5) * step(0.0, -dStruct);
  col += laserCol * (edge1 + edge2 * 0.8) * accentLaser * (1.0 + bass * 0.8);
  
  float centerLaser = 0.006 / (abs(symUv.x - 0.03) + 0.006) * smoothstep(0.85, 0.0, abs(uv.y));
  col += laserCol * centerLaser * accentLaser * 1.2;
  
  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
