/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy Hearts and Stars",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glossPower", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 70.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "goldSparkle", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  vec2 q = abs(p);
  float d = (q.x + q.y) * 0.7071 - r;
  return max(d, max(q.x, q.y) - r * 1.5);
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

  vec2 hUv = (uv - vec2(0.0, -0.1 + sin(t) * 0.05)) / (heartScale * (1.0 + beat * 0.15));
  float dH = sdHeart(hUv * 2.2);

  vec3 lPos = vec3(cos(t) * 0.6, sin(t) * 0.6 + 0.5, 0.7);
  vec3 norm = normalize(vec3(hUv.x, hUv.y - 0.3, sqrt(max(0.2 - dH, 0.01))));
  vec3 lDir = normalize(lPos - vec3(hUv, 0.0));
  vec3 hVec = normalize(lDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(norm, hVec), 0.0), glossPower);

  float heartMask = smoothstep(0.02, -0.02, dH);
  vec3 heartCol = (candyColor.rgb * (0.7 + 0.3 * norm.y) + vec3(1.0) * spec * 1.2) * heartMask;
  heartCol += vec3(1.0, 0.6, 0.8) * smoothstep(0.08, 0.0, abs(dH)) * 0.6;

  vec3 col = heartCol;
  for (float i = 0.0; i < 8.0; i++) {
    if (i >= bubbleDensity) break;
    float a = i * 0.785398 + t * 0.8;
    vec2 sPos = vec2(cos(a), sin(a)) * (0.6 + sin(t * 2.0 + i) * 0.15);
    float dS = sdStar(uv - sPos, 0.04 * (1.0 + beat * 0.5));
    float star = smoothstep(0.01, 0.0, dS);
    col += goldSparkle.rgb * star * sparkleGlow;
  }

  vec3 bg = vec3(0.08, 0.03, 0.09) + vec3(0.12, 0.05, 0.15) * (1.0 - length(uv));
  col = mix(bg, col, clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0));

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
