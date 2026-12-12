/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < 0.001) { gl_FragColor = vec4(0.0); return; }
  float a = atan(uv.y, uv.x);

  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float sym = floor(symmetry);
  float sector = 6.2831853 / sym;
  float sa = mod(a + 3.14159265, sector) - 0.5 * sector;
  vec2 p = vec2(cos(sa), sin(sa)) * r;

  float logR = -log(r) * tunnelDepth + loopProg * 2.0 + beatPulse * 0.15;
  float zIndex = floor(logR);
  float zFrac = fract(logR);

  float ring = abs(zFrac - 0.5) * 2.0;
  float poly = abs(p.y * (1.0 / r) * 1.5) - lineWidth * (1.0 + beatPulse * 0.5);
  float lattice = sin(logR * 6.2831853) * 0.5 + 0.5;

  float pattern = smoothstep(0.1, 0.0, abs(poly)) + smoothstep(0.15, 0.0, abs(ring - 0.5) * 0.5);
  pattern += smoothstep(0.08, 0.0, abs(sin(a * sym * 0.5 + logR * 3.14159265)));

  float atten = smoothstep(0.0, 0.15, r) * smoothstep(1.2, 0.3, r);
  vec3 baseCol = hsv2rgb(vec3(fract(hueShift + zIndex * 0.1 + loopProg), 0.75, 1.0));
  baseCol = mix(baseCol, primaryColor.rgb, 0.4);

  vec3 col = baseCol * pattern * glowIntensity * atten * (1.0 + beatPulse * 0.8);
  col += primaryColor.rgb * pow(pattern, 3.0) * 0.4;
  col = clamp(col, 0.0, 1.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
