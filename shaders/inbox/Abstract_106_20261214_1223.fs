/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tintColor", "TYPE": "color", "DEFAULT": [0.9, 0.1, 0.8, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv * plasmaScale;
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  vec2 q = vec2(0.0);
  q.x = sin(p.x + cLoop.x) + cos(p.y + cLoop.y);
  q.y = sin(p.y + cLoop.y) + cos(p.x - cLoop.x);

  vec2 r = vec2(0.0);
  r.x = sin(p.x + warpStrength * q.x + cLoop.y * 1.5) + beat * 0.3;
  r.y = cos(p.y + warpStrength * q.y + cLoop.x * 1.5);

  float f = 0.5 + 0.5 * sin(dot(p + r, vec2(1.2, 0.8)) + loopT * 2.0);
  float ring = sin(length(uv) * 8.0 - loopT * 2.0);
  f = mix(f, 0.5 + 0.5 * ring, 0.25);

  vec3 neon1 = hsv2rgb(vec3(fract(f * 0.8 + hueShift), saturation, 1.0));
  vec3 neon2 = mix(tintColor.rgb, hsv2rgb(vec3(fract(f * 0.5 + hueShift + 0.5), saturation, 1.0)), 0.5);

  vec3 finalColor = mix(neon1, neon2, clamp(length(r) * 0.5, 0.0, 1.0));
  finalColor *= (0.75 + 0.25 * beat);

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
