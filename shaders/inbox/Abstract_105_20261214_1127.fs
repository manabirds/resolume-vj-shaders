/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.8, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = cycle * 6.2831853;
  vec2 c = vec2(cos(loopAngle), sin(loopAngle));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec2 p = uv * warpScale;
  for(int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * twist + c.x * fi + beat * 0.5),
      cos(p.x * twist + c.y * fi + beat * 0.5)
    ) * 0.45;
  }
  
  float v1 = sin(p.x * 2.0 + c.x * 2.0);
  float v2 = cos(p.y * 2.0 + c.y * 2.0);
  float pattern = 0.5 + 0.5 * (v1 * v2);
  
  vec3 col1 = vec3(0.05, 0.95, 0.85); // Electric teal
  vec3 col2 = vec3(0.95, 0.05, 0.65); // Hot pink
  vec3 col3 = vec3(0.65, 0.0, 1.0);   // Purple
  
  vec3 col = mix(col1, col2, smoothstep(0.2, 0.8, pattern));
  col = mix(col, col3, 0.5 + 0.5 * sin(r * 5.0 - loopAngle * 2.0));
  
  float vortexRim = smoothstep(0.02, 0.0, abs(fract(r * 4.0 - cycle * 2.0) - 0.5) - 0.45);
  col += vortexRim * vec3(0.3, 0.6, 1.0) * (0.6 + beat);
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
