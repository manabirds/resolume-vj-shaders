/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.7 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 45.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994, -0.587785252);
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
  float bounce = abs(sin(t * 2.0)) * 0.08 + (0.2 + 0.8 * audioBass) * 0.06 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 2.0);
  
  vec2 pHeart = (uv - vec2(0.0, bounce - 0.05)) / heartScale;
  pHeart.y = -pHeart.y + 0.3;
  float dH = sdHeart(pHeart) * heartScale;
  
  vec2 eps = vec2(0.004, 0.0);
  float dHx1 = sdHeart((uv + eps.xy - vec2(0.0, bounce - 0.05)) / heartScale * vec2(1.0, -1.0) + vec2(0.0, 0.3)) * heartScale;
  float dHy1 = sdHeart((uv + eps.yx - vec2(0.0, bounce - 0.05)) / heartScale * vec2(1.0, -1.0) + vec2(0.0, 0.3)) * heartScale;
  vec3 n = normalize(vec3(dHx1 - dH, dHy1 - dH, 0.08));
  
  vec3 lDir = normalize(vec3(0.5, 0.7, 0.8));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + vDir);
  
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), glossiness);
  float rim = 1.0 - max(dot(n, vDir), 0.0);
  
  vec3 heartCol = candyColor.rgb * (diff * 0.7 + 0.4) + vec3(1.0) * spec * 0.9 + vec3(1.0, 0.7, 0.9) * pow(rim, 3.0) * 0.5;
  
  vec3 col = vec3(0.02, 0.01, 0.04);
  if (dH < 0.0) {
    col = heartCol;
  } else {
    col += candyColor.rgb * (0.015 / (dH + 0.015)) * 0.6;
  }
  
  for (float i = 0.0; i < 8.0; i += 1.0) {
    if (i >= sparkleDensity) break;
    float a = i * (6.2831853 / sparkleDensity) + t;
    vec2 sPos = vec2(cos(a), sin(a)) * (0.55 + 0.08 * sin(t * 3.0 + i));
    float dStar = sdStar5(uv - sPos, 0.06, 0.45);
    float starGlow = 0.008 / (max(dStar, 0.001) + 0.008);
    vec3 starCol = mix(vec3(1.0, 0.9, 0.2), vec3(0.3, 0.9, 1.0), fract(i * 0.3 + hueShift));
    col += starCol * pow(starGlow, 1.8) * 0.9;
  }
  
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
