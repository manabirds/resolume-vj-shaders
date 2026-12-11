/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy hearts and twinkling 5-point stars pop loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "starScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bubbleGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "bouncePulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * bouncePulse + audioBass * 0.4;
  
  vec2 hp = (uv - vec2(0.0, 0.05 + sin(t) * 0.05)) * (2.8 - beat * 0.3);
  hp.y = -hp.y;
  float dHeart = sdHeart(hp);
  
  vec2 sp = (uv - vec2(cos(t * 1.5) * 0.45, sin(t) * 0.3)) * (4.0 / starScale);
  float dStar = sdStar5(sp, 0.5, 0.45);
  
  vec2 e = vec2(0.003, 0.0);
  vec3 nHeart = normalize(vec3(sdHeart(hp + e.xy) - sdHeart(hp - e.xy), sdHeart(hp + e.yx) - sdHeart(hp - e.yx), 0.12));
  
  vec3 lightDir = normalize(vec3(0.4, -0.6, 0.8));
  float spec = pow(max(dot(reflect(-lightDir, nHeart), vec3(0.0, 0.0, 1.0)), 0.0), 30.0) * candyGloss;
  
  vec3 heartCol = hsv2rgb(vec3(fract(0.92 + hueShift), 0.85, 1.0));
  vec3 starCol = hsv2rgb(vec3(fract(0.15 + hueShift), 0.8, 1.0));
  
  vec3 bgCol = mix(vec3(0.12, 0.04, 0.15), vec3(0.02, 0.01, 0.05), length(uv));
  vec3 col = bgCol;
  
  float heartMask = smoothstep(0.02, -0.02, dHeart);
  vec3 heartShade = heartCol * (0.6 + 0.4 * nHeart.y) + vec3(spec);
  col = mix(col, heartShade, heartMask);
  
  float starMask = smoothstep(0.02, -0.02, dStar);
  col = mix(col, starCol * 1.2, starMask);
  
  float bokeh = sin(uv.x * 12.0 + t) * cos(uv.y * 12.0 - t);
  col += hsv2rgb(vec3(fract(0.7 + hueShift), 0.6, 1.0)) * smoothstep(0.7, 1.0, bokeh) * 0.3 * bubbleGlow;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
