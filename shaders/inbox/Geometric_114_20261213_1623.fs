/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv) + 0.001;
  float a = atan(uv.y, uv.x);

  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  a = mod(a + 3.14159265, sector) - 0.5 * sector;
  a = abs(a);

  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioBass);

  float z = (1.0 / r) * tunnelDepth + loopTime * 4.0;
  float ringId = floor(z);
  float zFrac = fract(z);

  vec2 p = vec2(a * r * 3.0, zFrac - 0.5);
  float d1 = abs(p.y) - 0.05 * (1.0 + beatPulse);
  float d2 = abs(cos(p.x * ringCount + sin(t + ringId))) * 0.15 - 0.04;
  float shape = min(d1, d2);
  float beam = smoothstep(0.08, 0.0, abs(shape));

  float starDist = abs(sin(a * sym * 0.5) * r - 0.15 * (1.0 + beatPulse * 0.5));
  float starGlow = 0.02 / (starDist + 0.015);

  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + z * 0.08 + sin(t) * 0.1), 0.85, 1.0));
  baseCol = mix(baseCol, primaryColor.rgb, 0.4);

  vec3 col = baseCol * (beam * 1.6 + starGlow * glowIntensity);
  col += vec3(0.1, 0.2, 0.3) * (1.0 / (r * 4.0 + 1.0));
  col = col / (1.0 + col * 0.6);

  gl_FragColor = vec4(col, 1.0);
}
