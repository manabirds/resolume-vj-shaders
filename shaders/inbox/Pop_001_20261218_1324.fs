/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Hearts Visual",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * vec2(p.x + p.y, p.x + p.y), p - 0.5 * vec2(p.x + p.y, p.x + p.y)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  vec2 st = uv * scale;
  vec2 id = floor(st);
  vec2 gv = fract(st) - 0.5;
  
  gv.y += sin(t + id.x) * 0.2;
  float d = heartSDF(gv * 1.5 + vec2(0.0, 0.2));
  
  vec3 heartCol = mix(vec3(1.0, 0.2, 0.6), vec3(0.2, 0.8, 1.0), sin(id.x + hueShift * tau) * 0.5 + 0.5);
  vec3 col = vec3(0.0);
  
  if(d < 0.0) {
    float spec = pow(max(0.0, 1.0 - length(gv - vec2(-0.1, 0.1))), 4.0);
    col = heartCol + vec3(spec * 0.6);
  }
  
  float edge = smoothstep(0.02, 0.0, abs(d));
  col += vec3(1.0) * edge * glowIntensity * (1.0 + audioBass * 0.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
