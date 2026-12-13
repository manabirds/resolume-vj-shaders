/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bounceAmp", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Exact Heart 2D SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-point diamond star SDF
float sdStar(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.70710678;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * bounceAmp + audioBass * 0.05;

  // Plump central bouncing candy heart
  vec2 hUV = (uv - vec2(0.0, tCircle.y * 0.08 + beat)) * 2.2;
  hUV.y = -hUV.y + 0.4; // Orient heart upright
  float dH = sdHeart(hUV);

  // 2.5D Candy Lighting Normals
  vec2 gradH = vec2(dFdx(dH), dFdy(dH));
  vec3 N = normalize(vec3(-gradH * 6.0, 0.4));
  vec3 L = normalize(vec3(0.5, 0.8, 1.0));
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * candyGloss;

  vec3 heartCol = hsv2rgb(vec3(fract(0.95 + hueShift), 0.8, 1.0));
  vec3 col = vec3(0.02, 0.0, 0.04); // Deep dark purple background

  if (dH < 0.0) {
    col = heartCol * (0.5 + 0.6 * diff) + vec3(spec);
    col += vec3(0.3, 0.8, 1.0) * smoothstep(-0.02, -0.06, dH); // Inner rim gradient
  }
  col += heartCol * smoothstep(0.08, 0.0, abs(dH)) * 0.8;

  // Twinkling Diamond Stars
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float ang = fi * (6.2831853 / sparkleCount) + t * 0.3;
    vec2 starPos = vec2(cos(ang), sin(ang)) * (0.65 + 0.05 * sin(tCircle.x * 2.0 + fi));
    float dS = sdStar(uv - starPos, 0.06 + 0.02 * sin(tCircle.y * 4.0 + fi));
    float starGlow = 0.006 / (max(dS, 0.0) + 0.005);
    col += hsv2rgb(vec3(fract(hueShift + fi * 0.12), 0.7, 1.0)) * starGlow;
  }

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
