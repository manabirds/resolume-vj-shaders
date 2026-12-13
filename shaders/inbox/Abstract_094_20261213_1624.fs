/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "colorFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaDetail", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "coreTint", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float twist = vortexTwist * exp(-r * 1.5) + sin(t) * 0.5;
  a += twist;

  vec2 p = vec2(cos(a), sin(a)) * r * plasmaDetail;
  float v1 = sin(p.x + t);
  float v2 = sin(p.y + cos(t));
  float v3 = sin(p.x + p.y + t);
  float v4 = sin(length(p) * 2.0 - t * 2.0);
  float plasma = (v1 + v2 + v3 + v4) * 0.25;

  float hue = fract(hueShift + plasma * 0.35 + r * 0.4 + sin(t) * 0.15);
  vec3 neon = hsv2rgb(vec3(hue, 0.9, 1.0));
  neon = mix(neon, coreTint.rgb, smoothstep(0.6, 0.0, r));

  vec3 col = neon * (1.1 + beat * 0.5) * glowIntensity;
  col += vec3(0.04, 0.02, 0.06);
  col = col / (1.0 + col * 0.35);

  gl_FragColor = vec4(col, 1.0);
}
