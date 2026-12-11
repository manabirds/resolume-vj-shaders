/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.65, 1.0] },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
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
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * bounce + audioBass * 0.4;
  
  // Bouncing heart animation
  float heartY = sin(loopT) * 0.08 + beat * 0.05;
  vec2 heartUV = (uv - vec2(0.0, heartY + 0.05)) / ((1.0 + beat * 0.15) * heartScale);
  // Exact cardioid flip adjustment
  float dH = sdHeart(vec2(heartUV.x, -heartUV.y * 1.2 + 0.4));
  
  // Candy 2.5D specular & jelly normal
  vec2 eps = vec2(0.005, 0.0);
  vec3 n = normalize(vec3(
    sdHeart(vec2(heartUV.x + eps.x, -heartUV.y * 1.2 + 0.4)) - sdHeart(vec2(heartUV.x - eps.x, -heartUV.y * 1.2 + 0.4)),
    -(sdHeart(vec2(heartUV.x, -(heartUV.y + eps.x) * 1.2 + 0.4)) - sdHeart(vec2(heartUV.x, -(heartUV.y - eps.x) * 1.2 + 0.4))),
    0.15
  ));
  
  vec3 lightPos = normalize(vec3(cos(loopT) * 0.8, 0.8, 0.9));
  vec3 hDir = normalize(lightPos + vec3(0.0, 0.0, 1.0));
  float diff = max(dot(n, lightPos), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), glossiness);
  
  vec3 basePink = hsv2rgb(vec3(fract(hueShift + 0.92), 0.75, 1.0)) * candyColor.rgb;
  vec3 candy = (basePink * (0.6 + diff * 0.5) + vec3(1.0) * spec * 1.2);
  float heartMask = smoothstep(0.015, -0.015, dH);
  
  // Orbiting stars
  float starA = loopT * 1.5;
  vec2 starP1 = uv - vec2(cos(starA) * 0.55, sin(starA) * 0.45);
  vec2 starP2 = uv - vec2(cos(starA + 3.14159) * 0.55, sin(starA + 3.14159) * 0.45);
  float dStar = min(sdStar5(starP1, 0.09, 0.45), sdStar5(starP2, 0.07, 0.45));
  float starMask = smoothstep(0.01, -0.01, dStar);
  
  // 4-point Diamond Sparkles
  vec2 spUV = fract(uv * 3.5 + vec2(sin(loopT * 0.5), cos(loopT * 0.5))) - 0.5;
  float sparkle = 0.008 / (abs(spUV.x) * abs(spUV.y) + 0.002) * sparkleGlow;
  
  // Composite
  vec3 col = candy * heartMask;
  col += vec3(1.0, 0.9, 0.3) * starMask;
  col += hsv2rgb(vec3(fract(hueShift + 0.15), 0.8, 1.0)) * sparkle * 0.25;
  
  // Pastel soft background
  vec3 bgCol = mix(vec3(0.08, 0.02, 0.09), vec3(0.02, 0.01, 0.05), length(uv));
  col += bgCol * (1.0 - heartMask);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
