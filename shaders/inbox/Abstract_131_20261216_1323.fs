/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "plasmaBands", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "energyPulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }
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
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float bass = (audioBass > 0.001) ? audioBass : (0.5 + 0.5 * cos(phase * 6.2831853));
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float angle = theta + swirlTwist * log(r + 0.35) + tCirc.x * 0.8;
  vec2 warped = vec2(cos(angle), sin(angle)) * r * 1.4;
  
  float wave1 = sin(warped.x * plasmaBands + tCirc.y * 2.0 + sin(warped.y * 3.0));
  float wave2 = cos(warped.y * plasmaBands - tCirc.x * 2.0 + cos(warped.x * 3.0));
  float field = 0.5 + 0.25 * (wave1 + wave2);
  
  field += 0.2 * sin(r * 10.0 - loopTime * 2.0 + bass * energyPulse);
  vec3 col = hsv2rgb(vec3(fract(field * 0.65 + hueShift + loopTime * 0.1), saturation, clamp(0.3 + field * 0.7, 0.0, 1.0)));
  col += vec3(0.2, 0.1, 0.3) * (1.0 - smoothstep(0.0, 0.8, r));
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
