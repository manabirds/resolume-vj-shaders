/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Neon Plasma Vortex Abstract Flow",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "contrastBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.2 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float twist = a + vortexTwist / (r + 0.15) + sin(t) * 0.5;
  vec2 p = vec2(cos(twist), sin(twist)) * r * plasmaScale;

  vec2 warp = vec2(
    sin(p.x * 2.0 + t + audioBass * 0.5),
    cos(p.y * 2.0 - t + audioMed * 0.5)
  );
  p += warp * 0.6;

  float v1 = sin(p.x * 1.5 + t);
  float v2 = cos(p.y * 1.8 - t);
  float v3 = sin((p.x + p.y) * 2.0 + t * 1.5);
  float v = (v1 + v2 + v3) * 0.333;

  float intensity = pow(abs(v), 1.2) * contrastBoost * (0.8 + 0.3 * beat);
  float hue = fract(0.1 * p.x + 0.2 * p.y + t * 0.1 + hueShift + audioBass * 0.1);
  vec3 col = hsv2rgb(vec3(hue, saturation, intensity));

  float vignette = smoothstep(1.3, 0.3, r);
  col *= vignette;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
