/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Pop 3D Hearts & Sparkling Stars Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.55, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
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
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.25 + audioBass * 0.5);
  
  // Background pastel candy bounce gradient
  vec3 bgCol = mix(vec3(0.08, 0.02, 0.06), vec3(0.03, 0.06, 0.12), uv.y + 0.5);
  
  // Plump bouncy center heart
  vec2 heartUV = uv / (heartScale * (1.0 + beat * 0.25));
  heartUV.y = -heartUV.y + 0.25 + sin(t) * 0.06; // flip correctly & gentle bob
  float dH = sdHeart(heartUV);
  
  // 2.5D analytical normal on heart
  float eps = 0.005;
  float dX = sdHeart(heartUV + vec2(eps, 0.0)) - sdHeart(heartUV - vec2(eps, 0.0));
  float dY = sdHeart(heartUV + vec2(0.0, eps)) - sdHeart(heartUV - vec2(0.0, eps));
  vec3 n = normalize(vec3(-dX, -dY, 0.25));
  
  // Moving 3D glossy studio light
  vec3 lightDir = normalize(vec3(cos(t * 1.5) * 0.5, 0.8, 0.7));
  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 24.0) * glossiness;
  float rim = pow(1.0 - clamp(dot(n, vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 2.5) * 0.7;
  
  vec3 heartCol = mix(candyColor.rgb, vec3(1.0, 0.4, 0.7), fract(hueShift));
  vec3 glossyHeart = heartCol * (diff * 0.7 + 0.4) + vec3(1.0, 0.95, 0.98) * spec * 1.5 + rim * vec3(1.0, 0.8, 0.9);
  
  float heartMask = smoothstep(0.01, -0.01, dH);
  
  // Floating sparkling stars & candy bokeh bubbles
  vec3 sparkleLayer = vec3(0.0);
  for(float i = 0.0; i < 8.0; i++) {
    if (i >= sparkleDensity) break;
    float angle = i * (6.2831853 / 8.0) + t * 0.5;
    float rad = 0.48 + sin(t * 2.0 + i) * 0.08;
    vec2 starPos = vec2(cos(angle), sin(angle)) * rad;
    float dStar = sdStar5(uv - starPos, 0.06, 0.45);
    float starGlow = 0.004 / (abs(dStar) + 0.008);
    sparkleLayer += starGlow * vec3(1.0, 0.9, 0.3) * (0.8 + beat);
  }
  
  vec3 col = bgCol;
  col = mix(col, glossyHeart, heartMask);
  col += sparkleLayer;
  
  // Soft highlight compression & output
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
