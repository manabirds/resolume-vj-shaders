/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "swirlDetail", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryTone", "TYPE": "color", "DEFAULT": [0.1, 0.8, 0.9, 1.0] },
    { "NAME": "accentTone", "TYPE": "color", "DEFAULT": [0.9, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.1, 0.4, 0.7)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * swirlDetail;
  for (float i = 1.0; i <= 3.0; i += 1.0) {
    vec2 shift = vec2(sin(p.y * i + t * 0.8), cos(p.x * i - t * 0.8));
    p += shift * 0.4;
  }

  float v = sin(p.x + t) * cos(p.y - t) + sin(p.x + p.y + beat);
  vec3 col = mix(primaryTone.rgb, accentTone.rgb, 0.5 + 0.5 * sin(v * 2.0 + hueShift * 6.283));
  col += palette(v * 0.3 + t * 0.1) * colorSaturation * 0.5;
  col *= 0.6 + 0.4 * cos(length(uv) * 2.0);

  gl_FragColor = vec4(col, 1.0);
}
