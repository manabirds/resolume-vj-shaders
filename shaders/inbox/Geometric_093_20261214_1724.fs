/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "ringsCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "rotSymmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "colorMode", "TYPE": "color", "DEFAULT": [0.1, 0.85, 1.0, 1.0] }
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
  float sym = 6.2831853 / floor(rotSymmetry);
  float sa = mod(a + 0.5 * sym, sym) - 0.5 * sym;
  vec2 sp = vec2(cos(sa), sin(sa)) * r;

  float shape = 1000.0;
  for (float i = 1.0; i <= 8.0; i += 1.0) {
    if (i > ringsCount) break;
    float rad = i * 0.09 * (1.0 + 0.06 * beat + 0.08 * audioBass);
    float circleDist = abs(r - rad);
    float flowerDist = abs(sp.x - rad * (0.8 + 0.2 * sin(t + i * 1.5)));
    shape = min(shape, min(circleDist, flowerDist));
  }

  float rayAngle = abs(sin(sa * (floor(rotSymmetry) * 0.5) + t)) * r;
  shape = min(shape, abs(rayAngle - 0.02));

  float core = smoothstep(lineWidth, 0.0, shape);
  float glow = exp(-shape * 45.0) * glowIntensity;

  vec3 baseCol = hsv2rgb(vec3(fract(r * 0.8 - t * 0.15 + hueShift), 0.85, 1.0)) * colorMode.rgb;
  vec3 col = baseCol * (core * 1.2 + glow * 1.4);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
