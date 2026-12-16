/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetryPetals", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowWidth", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "ringRays", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mandalaColor", "TYPE": "color", "DEFAULT": [0.95, 0.8, 0.3, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  
  float bass = (audioBass > 0.001) ? audioBass : (0.5 + 0.5 * cos(phase * 6.2831853));
  float r = length(uv);
  float phi = atan(uv.y, uv.x) + loopTime * 0.25;
  
  float petalSeg = 6.2831853 / floor(max(symmetryPetals, 4.0));
  float symPhi = abs(mod(phi, petalSeg) - petalSeg * 0.5);
  vec2 symP = vec2(cos(symPhi), sin(symPhi)) * r;
  
  float lines = 0.0;
  for(int i = 1; i <= 4; i++) {
    float rad = float(i) * 0.11 + sin(loopTime + float(i)) * 0.02;
    lines += (0.003 * glowWidth) / (abs(length(symP - vec2(rad, 0.0)) - rad * 0.6) + 0.004);
    lines += (0.002 * glowWidth) / (abs(r - rad) + 0.003);
  }
  
  vec3 base = hsv2rgb(vec3(fract(r * 0.4 + loopTime * 0.1 + hueShift), 0.8, 1.0)) * mandalaColor.rgb;
  vec3 col = base * lines * (0.8 + bass * 0.8) * smoothstep(0.65, 0.1, r);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
