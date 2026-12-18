/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.14159 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699, -0.58778525);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-sin(0.62831853), cos(0.62831853)) - vec2(0.0, -r);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

vec3 candyPalette(float t, float s) {
  return 0.55 + 0.45 * cos(6.2831853 * (vec3(1.0, 1.0, 1.0) * t + vec3(s, s + 0.33, s + 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float bounce = abs(sin(tLoop * 2.0)) * 0.15 + (audioBass + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0)) * 0.12;

  vec3 bg = mix(vec3(0.08, 0.03, 0.12), vec3(0.18, 0.04, 0.22), uv.y + 0.5);
  vec2 hUv = (uv - vec2(0.0, -0.05 + bounce)) / (heartSize * (1.0 + bounce * 0.6));
  hUv.y = -hUv.y + 0.3;
  
  float dH = sdHeart(hUv * 2.2);
  vec3 heartColor = candyPalette(0.1, hueShift);
  vec2 lightDir = normalize(vec2(cos(lightAngle), sin(lightAngle)));
  
  float spec = 0.0;
  float rim = 0.0;
  if (dH < 0.0) {
    vec2 norm = normalize(vec2(dFdx(dH), dFdy(dH)) + vec2(0.0001));
    spec = pow(max(dot(norm, lightDir), 0.0), 16.0) * 0.85;
    rim = pow(1.0 + dH * 3.0, 3.0) * 0.4;
  }
  
  float heartMask = smoothstep(0.02, -0.02, dH);
  float heartGlow = exp(-max(dH, 0.0) * 8.0) * glowIntensity * 0.6;
  vec3 col = bg + heartColor * heartMask * (0.8 + spec + rim) + heartColor * heartGlow;

  vec2 sUv = uv + vec2(sin(tLoop + uv.y * 3.0), cos(tLoop + uv.x * 3.0)) * 0.1;
  vec2 sGrid = fract(sUv * starDensity + 0.5) - 0.5;
  float dStar = sdStar5(sGrid, 0.18, 0.45);
  float starMask = smoothstep(0.02, -0.02, dStar);
  vec3 starCol = candyPalette(0.65, hueShift + 0.3);
  col += starCol * starMask * 0.9 + starCol * exp(-max(dStar, 0.0) * 12.0) * 0.4;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
