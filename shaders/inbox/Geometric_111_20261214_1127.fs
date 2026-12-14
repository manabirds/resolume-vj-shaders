/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "folds", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "goldAccent", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float f = floor(folds);
  float seg = 6.2831853 / f;
  a = abs(mod(a + loopAngle * 0.25, seg) - seg * 0.5);
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float pattern = 0.0;
  float maxIter = floor(complexity);
  for(float i = 1.0; i <= 5.0; i++) {
    if (i > maxIter) break;
    p = abs(p * 1.35) - vec2(0.25, 0.12);
    float circle = abs(length(p) - 0.18 * (1.0 + beat * 0.15));
    pattern += 0.006 / (circle + 0.008);
  }
  
  float rings = smoothstep(0.015, 0.0, abs(fract(r * 8.0 - loopAngle * 0.5) - 0.5) - 0.46);
  pattern += rings * 0.6;
  
  vec3 cyan = vec3(0.1, 0.85, 1.0);
  vec3 gold = vec3(1.0, 0.8, 0.25);
  vec3 col = mix(cyan, gold, goldAccent * (0.5 + 0.5 * sin(r * 10.0 + loopAngle)));
  if (hueShift > 0.001) {
    col = mix(col, col.gbr, hueShift);
  }
  
  col *= pattern * glowIntensity * smoothstep(1.1, 0.2, r);
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
