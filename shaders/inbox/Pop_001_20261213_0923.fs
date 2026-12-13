/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Glossy Pop Candy Hearts and Stars",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bubbleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "popScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pinkColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "yellowColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.15, 1.0] }
  ]
}*/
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

// Exact Plump Heart SDF
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

// 4-Point Twinkle Diamond Sparkle
float sdSparkle(vec2 p, float r) {
  p = abs(p);
  float d = length(p);
  return (p.x + p.y) * 0.7071 - r * 0.35 + pow(d, 2.0) * 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.2 + audioBass * 0.35);
  
  vec3 col = vec3(0.0);
  
  // Central Bouncing Glossy Heart
  vec2 hUV = uv / (popScale * (1.0 + beat * 0.25));
  hUV.y += 0.08 + sin(t) * 0.04;
  // Standardize heart space
  float dH = sdHeart(hUV * 2.2 + vec2(0.0, 0.6));
  
  if (dH < 0.0) {
    // 2.5D glossy normal lighting
    vec2 gN = normalize(vec2(dFdx(dH), dFdy(dH)) + 0.0001);
    vec3 N = vec3(gN, sqrt(max(0.0, 1.0 - dot(gN, gN))));
    vec3 L = normalize(vec3(0.3, 0.6, 0.7));
    float diff = clamp(dot(N, L) * 0.5 + 0.5, 0.0, 1.0);
    float spec = pow(clamp(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 24.0) * glossiness;
    float rim = pow(1.0 - clamp(N.z, 0.0, 1.0), 2.5);
    
    col = mix(pinkColor.rgb, vec3(1.0, 0.8, 0.9), diff * 0.6);
    col += vec3(1.0) * spec;
    col += yellowColor.rgb * rim * 0.7;
  } else {
    col += pinkColor.rgb * (0.01 / (dH + 0.02)) * 0.3;
  }
  
  // Orbiting Sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = t + fi * 1.5707963;
    vec2 spPos = vec2(cos(ang), sin(ang)) * (0.35 + sin(t * 2.0 + fi) * 0.05);
    float dSp = sdSparkle(uv - spPos, 0.06);
    float sparkGlow = 0.003 / (max(dSp, 0.001) + 0.008);
    col += yellowColor.rgb * sparkGlow * glossiness;
  }
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
