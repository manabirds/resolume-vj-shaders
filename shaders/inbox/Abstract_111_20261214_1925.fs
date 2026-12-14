/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "waveDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.00, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.4;
  
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  // Seamless swirling vortex coordinate
  vec2 tCirc = vec2(cos(t), sin(t));
  float twist = angle + r * vortexTwist + tCirc.x * 0.5;
  
  float v1 = sin(uv.x * waveDensity + tCirc.x * 2.0 + sin(twist * 2.0));
  float v2 = cos(uv.y * waveDensity + tCirc.y * 2.0 + cos(twist * 2.0));
  float plasma = (v1 + v2 + sin(twist + tCirc.x)) * 0.333;
  
  plasma += beat * sin(r * 12.0 - t * 2.0) * 0.3;
  
  vec3 col = palette(plasma + hueShift + r * 0.2);
  col = mix(vec3(dot(col, vec3(0.333))), col, saturation);
  
  // Subtle central darkening to ensure foreground graphics remain crisp
  col *= 0.6 + 0.4 * smoothstep(0.0, 0.4, r);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
