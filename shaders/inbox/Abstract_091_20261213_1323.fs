/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "turbulence", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.8, "MAX": 2.5 },
    { "NAME": "baseTint", "TYPE": "color", "DEFAULT": [0.95, 0.3, 1.0, 1.0] },
    { "NAME": "glowSpec", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + audioBass * 0.5);
  vec2 p = uv * (turbulence + beat);
  
  for (int i = 1; i < 5; i++) {
    float fi = float(i);
    p.x += 0.3 / fi * sin(fi * 2.5 * p.y + tCircle.x * 2.0 + fi);
    p.y += 0.3 / fi * cos(fi * 2.5 * p.x + tCircle.y * 2.0 - fi);
  }
  
  float val = sin(p.x + p.y + tCircle.x) * cos(p.x - p.y + tCircle.y);
  val = 0.5 + 0.5 * val;
  
  float colIndex = val * colorSpread + hueShift;
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(colIndex) + vec3(0.0, 0.33, 0.67)));
  col *= mix(vec3(1.0), baseTint.rgb, 0.7);
  
  float highlight = pow(val, 4.0) * glowSpec;
  col += vec3(highlight) * 1.2;
  col = pow(col, vec3(contrast));
  
  col *= smoothstep(1.4, 0.2, length(uv));
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
