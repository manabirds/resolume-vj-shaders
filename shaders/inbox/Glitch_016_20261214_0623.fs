/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Neon RGB Cyber Glitch Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "streamSpeed", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "blockComplexity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float patternStream(vec2 uv, float t) {
  vec2 grid = floor(vec2(uv.x * 30.0, uv.y * 12.0));
  float n = hash12(grid);
  float flow = fract(uv.y * 3.0 - t * streamSpeed * (0.3 + 0.7 * n));
  float digit = step(0.65, hash12(grid + floor(flow * 10.0)));
  return digit * smoothstep(0.4, 0.0, abs(fract(uv.x * 30.0) - 0.5));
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

  float sliceId = floor(uv.y * sliceDensity);
  float shiftNoise = sin(sliceId * 3.5 + t * 4.0) * cos(sliceId * 1.8 - t * 2.0);
  float trigger = step(0.7 - blockComplexity * 0.2, abs(shiftNoise));
  float shift = shiftNoise * splitAmount * trigger * (1.0 + beat * 1.2);

  vec2 uvR = uv + vec2(shift, 0.0);
  vec2 uvG = uv;
  vec2 uvB = uv - vec2(shift * 1.2, 0.0);

  float r = patternStream(uvR, t);
  float g = patternStream(uvG, t + 0.1);
  float b = patternStream(uvB, t + 0.2);

  vec2 boxUv = abs(uv);
  float border = smoothstep(0.02, 0.0, abs(max(boxUv.x, boxUv.y) - 0.75));
  float crossGrid = smoothstep(0.004, 0.0, abs(fract(uv.x * 6.0) - 0.5)) * 0.15;

  vec3 col = vec3(r, g * 0.85, b * 1.2);
  col += vec3(0.0, 1.0, 0.9) * border * (0.6 + beat * 0.4);
  col += vec3(0.8, 0.2, 0.9) * crossGrid;
  col *= glowIntensity;

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
