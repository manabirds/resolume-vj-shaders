/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioLaser", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0;
  
  vec3 col = vec3(0.0);
  float beat = pow(audioBass, 2.0) * audioLaser;
  
  for(float i = 0.0; i < 8.0; i++) {
    if(i >= gateCount) break;
    float z = fract(i / gateCount - t);
    if(z <= 0.01) continue;
    vec2 p = uv / z;
    float d = hexDist(p);
    float edge = abs(d - 0.5);
    float beam = exp(-edge * 25.0 * z) * bloomPower;
    vec3 c = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.0, 0.6), fract(i * 0.3 + hueShift));
    col += c * beam * (1.0 - z);
  }
  
  float fan = exp(-abs(abs(uv.x) - uv.y * 0.7 - 0.1) * 30.0) * step(0.0, uv.y);
  col += vec3(0.2, 0.5, 1.0) * fan * (1.0 + beat * 2.5);
  
  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
