/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beatBounce", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass) * beatBounce;

  // Isometric projection coordinates
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale * 0.5;
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  // Seamless cyclic height wave
  float distOrigin = length(id * 0.25);
  float h = sin(distOrigin * 2.0 - t) * cos(id.x * 0.4 + t) * waveHeight;
  h += beat * 0.5 * sin(id.y * 0.5 + t);

  // Hexagonal isometric sub-faces (Top, Left, Right)
  float a = atan(f.y, f.x);
  float sector = floor(mod((a + 3.14159265) / (6.2831853 / 3.0), 3.0));
  vec3 shade = vec3(0.15);
  if (sector == 0.0) shade = vec3(0.55); // Top face light
  else if (sector == 1.0) shade = vec3(0.35); // Right face mid
  else shade = vec3(0.2); // Left face dark

  float edge = smoothstep(0.48, 0.42, max(abs(f.x), abs(f.y)));
  float wire = smoothstep(0.44, 0.48, max(abs(f.x), abs(f.y)));

  vec3 neonColor = hsv(0.55 + hueShift + (id.x + id.y) * 0.05, 0.85, 1.0);
  vec3 col = shade * (0.5 + 0.5 * h) + wire * neonColor * edgeGlow * (1.2 + beat);

  gl_FragColor = vec4(col, 1.0);
}
