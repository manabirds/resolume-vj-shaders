/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.15, "MAX": 0.7 },
    { "NAME": "candyColorA", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.65, 1.0] },
    { "NAME": "candyColorB", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  // Plump bouncy glossy center heart
  vec2 hUv = uv / (heartScale * (1.0 + beat * 0.18));
  hUv.y -= 0.15;
  float dH = sdHeart(vec2(hUv.x, -hUv.y * 1.1));
  float heartMask = smoothstep(0.02, -0.02, dH);

  // 2.5D lighting on heart
  vec2 hNorm = normalize(vec2(dFdx(dH), dFdy(dH)) + 0.0001);
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
  float spec = pow(max(0.0, dot(vec3(-hNorm, 0.6), lightDir)), 14.0) * heartMask;

  // Orbiting stars
  float starAng = t + 0.5;
  vec2 starPos = vec2(cos(starAng), sin(starAng)) * 0.42;
  float dS = sdStar5(uv - starPos, 0.08, 0.45);
  float starMask = smoothstep(0.015, -0.015, dS);

  // Twinkling 4-point sparkle diamonds
  vec2 spPos = vec2(cos(-t * 1.5), sin(-t * 1.5)) * 0.35;
  vec2 sUv = abs(uv - spPos);
  float sparkle = (0.012 / (sUv.x + sUv.y + 0.001)) * (0.6 + 0.4 * sin(t * 4.0));

  // Colorful floating bokeh rings
  float bokeh = 0.0;
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    vec2 bPos = vec2(sin(t + fi * 1.6), cos(t * 0.8 + fi * 1.2)) * 0.38;
    bokeh += smoothstep(0.08, 0.04, length(uv - bPos)) * 0.3;
  }

  vec3 col = mix(candyColorA.rgb, candyColorB.rgb, uv.y + 0.5) * heartMask;
  col += vec3(1.0, 0.95, 0.8) * spec * 1.2;
  col += vec3(1.0, 0.9, 0.3) * starMask * 1.3;
  col += vec3(1.0) * sparkle * 0.9;
  col += candyColorB.rgb * bokeh;
  col *= glowPower;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
