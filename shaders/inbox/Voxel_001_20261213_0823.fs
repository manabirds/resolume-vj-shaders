/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.7, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  mat2 iso = mat2(1.7320508, 1.0, -1.7320508, 1.0) * 0.5;
  vec2 guv = iso * uv * gridScale;
  vec2 cell = floor(guv);
  vec2 f = fract(guv);

  vec2 center = cell + 0.5;
  float dist = length(center / gridScale);
  float wave = sin(dist * 5.0 - t + beat * 1.5) * cos(center.x * 0.3 + t * 0.5) * waveHeight;

  float edge = 1.0 - smoothstep(0.0, 0.1, min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y)));
  float sub = step(f.x, f.y);
  float topFace = step(0.35, f.x + f.y) * step(f.x + f.y, 1.35);
  vec3 faceShade = mix(vec3(0.15, 0.16, 0.2), vec3(0.08, 0.09, 0.12), sub);
  faceShade = mix(faceShade, vec3(0.35, 0.38, 0.42), topFace);
  faceShade *= clamp(0.7 + wave * 0.4, 0.2, 1.5);

  vec3 neon = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(dist * 4.0 + t + hueShift * 6.283));
  vec3 col = faceShade + neon * edge * edgeGlow * (0.8 + 0.4 * beat);
  col += neon * pow(clamp(wave, 0.0, 1.0), 3.0) * 0.5;
  col = col / (1.0 + col * 0.5);

  gl_FragColor = vec4(col, 1.0);
}
