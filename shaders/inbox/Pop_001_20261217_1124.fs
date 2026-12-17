/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.65, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5*max(p.x+p.y, 0.0), p - 0.5*max(p.x+p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994375, -0.587785252292);
  const vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0) * r;
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioBass);

  vec3 bg = mix(vec3(0.05, 0.02, 0.09), vec3(0.12, 0.04, 0.18), uv.y + 0.5);

  // Center Glossy Heart
  vec2 hUv = (uv - vec2(0.0, sin(tLoop) * 0.06)) * (2.4 / uScale) / (1.0 + beatPulse * 0.15);
  hUv.y = -hUv.y + 0.25;
  float dH = sdHeart(hUv);

  vec3 col = bg;
  if (dH < 0.0) {
    vec2 eps = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(sdHeart(hUv + eps.xy) - sdHeart(hUv - eps.xy),
                            sdHeart(hUv + eps.yx) - sdHeart(hUv - eps.yx), 0.12));
    vec3 lightDir = normalize(vec3(cos(tLoop), 0.8, sin(tLoop) * 0.5 + 0.5));
    float diff = clamp(dot(n, lightDir), 0.2, 1.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * uGloss;
    vec3 candy = mix(primaryColor.rgb, vec3(1.0, 0.85, 0.95), -dH * 1.5);
    col = candy * diff + vec3(1.0) * spec;
  }
  col += primaryColor.rgb * exp(-max(dH, 0.0) * 14.0) * 0.8;

  // Orbiting Star Jewels
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float a = tLoop + fi * 1.570796;
    vec2 sPos = vec2(cos(a) * 0.45, sin(a) * 0.35);
    float dStar = sdStar5(uv - sPos, 0.08, 0.45);
    float starGlow = exp(-max(dStar, 0.0) * 35.0);
    col += vec3(1.0, 0.85, 0.25) * starGlow * (0.9 + beatPulse);
  }

  gl_FragColor = vec4(col, 1.0);
}
