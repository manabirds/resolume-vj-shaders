/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "gateShape", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 8.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.7, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float polySDF(vec2 p, float sides) {
  float a = atan(p.y, p.x) + 3.1415926 / sides;
  float r = 6.2831853 / sides;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  
  float z = 1.0 / (r + 0.08);
  float travel = cycle * 8.0 * tunnelDensity;
  float zGrid = z + travel;
  float cellZ = floor(zGrid);
  float fracZ = fract(zGrid);
  
  float twist = sin(cellZ * 0.35 + cycle * 6.2831853) * 0.4;
  float cosT = cos(twist), sinT = sin(twist);
  vec2 rotUV = mat2(cosT, -sinT, sinT, cosT) * (uv * z);
  
  float d = polySDF(rotUV, floor(gateShape));
  float gateBorder = abs(d - 1.8);
  float beam = (0.04 / (gateBorder + 0.03)) * (1.0 - fracZ) * (0.8 + beat * 1.2);
  
  vec3 c1 = cyanColor.rgb;
  vec3 c2 = magentaColor.rgb;
  if (hueShift > 0.001) {
    c1 = mix(c1, c1.gbr, hueShift);
    c2 = mix(c2, c2.brg, hueShift);
  }
  
  vec3 gateCol = mix(c1, c2, 0.5 + 0.5 * sin(cellZ * 1.2 + cycle * 6.2831853));
  vec3 col = gateCol * beam * smoothstep(0.04, 0.18, r);
  
  float centerLaser = 0.01 / (r + 0.01) * beat;
  col += c1 * centerLaser * 0.6;
  
  col *= glowIntensity;
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
