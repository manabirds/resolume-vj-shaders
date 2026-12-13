/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometric Mandala Tunnel",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "goldTint", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 }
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

  float r = length(uv) + 0.001;
  float a = atan(uv.y, uv.x);

  float sym = floor(symmetry);
  a = mod(a, 6.2831853 / sym) - 3.14159265 / sym;
  vec2 p = vec2(cos(a), sin(a)) * r;

  float z = (1.0 / r) * tunnelDepth + t * 0.4;
  float zLoop = mod(z, 2.0);

  vec3 col = vec3(0.0);
  for (float i = 1.0; i <= 6.0; i++) {
    if (i > complexity) break;
    vec2 q = p * rot(t * 0.2 + i * 0.5 + zLoop * 0.3);
    q = abs(fract(q * (i * 0.8 + 1.0) + vec2(0.0, zLoop * 0.2)) - 0.5);
    float d = min(abs(q.x - q.y), min(q.x, q.y));
    float beam = smoothstep(0.06, 0.0, d);
    vec3 cLayer = mix(vec3(0.1, 0.6, 1.0), vec3(1.0, 0.75, 0.2), goldTint + 0.3 * sin(i + t));
    col += cLayer * beam * (0.6 / i) * (1.0 + beat * 0.8);
  }

  float rings = smoothstep(0.08, 0.0, abs(fract(z * 1.5) - 0.5) * 0.5);
  col += vec3(0.9, 0.8, 0.5) * rings * 0.5;
  col *= smoothstep(0.0, 0.25, r) * glowIntensity;

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
