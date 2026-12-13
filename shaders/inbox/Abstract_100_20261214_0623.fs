/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Psychedelic Neon Plasma Vortex",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "frequency", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "paletteCycle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 }
  ]
}*/
mat2 rot(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  uv *= rot(t * 0.15 + r * swirlTwist);

  vec2 q = uv * frequency;
  vec2 warp1 = vec2(
    sin(q.y + cos(t) * 1.2 + beat * 0.3),
    cos(q.x - sin(t) * 1.2)
  );
  vec2 warp2 = vec2(
    sin(dot(q + warp1 * warpStrength, vec2(1.2, 0.8)) + t),
    cos(dot(q - warp1 * warpStrength, vec2(0.7, 1.4)) - t)
  );

  float plasma = sin(q.x + warp2.x * 2.0) * cos(q.y + warp2.y * 2.0);
  plasma += sin(length(uv + warp2 * 0.5) * 8.0 - t * 2.0) * 0.5;
  plasma = plasma * 0.5 + 0.5;
  plasma = pow(plasma, contrast);

  float colPhase = plasma * paletteCycle + t * 0.1;
  vec3 col = 0.5 + 0.5 * cos(colPhase * 6.2831853 + vec3(0.0, 0.33, 0.67) * 6.2831853);
  col += vec3(0.1, 0.3, 0.5) * (1.0 - smoothstep(0.0, 0.8, r));

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
