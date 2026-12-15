/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Psychedelic Domain-Warped Neon Plasma Aurora",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "fluidTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.35;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  vec2 p = uv * plasmaScale;
  vec2 tVec = vec2(cos(cycle), sin(cycle));
  
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(sin(p.y * fluidTwist + tVec.x * fi), cos(p.x * fluidTwist + tVec.y * fi)) * 0.5;
  }
  
  float v = sin(p.x + p.y + cycle) * 0.5 + 0.5;
  float v2 = cos(length(p) * 2.0 - cycle * 1.5) * 0.5 + 0.5;
  
  vec3 col = hsv2rgb(vec3(fract(v * 0.7 + v2 * 0.3 + hueShift + beat * 0.2), 0.9, 1.0));
  col *= (0.7 + 0.3 * sin(uv.y * 10.0 + cycle)) * brightness;
  col = col / (1.0 + col * 0.3);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
