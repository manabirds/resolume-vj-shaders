/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glossy Candy Hearts and Pop Sparkles",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  vec2 k1 = vec2(0.809016994375, -0.587785252292);
  vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = vec2(-0.587785252292, -0.809016994375);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);

  // Plump central candy heart with bounce
  vec2 hp = uv / (heartScale * (1.0 + sin(t * 2.0) * bounce * 0.15 + beat * 0.2));
  hp.y += 0.12;
  hp.y = -hp.y;
  float dHeart = sdHeart(hp * 2.2);

  // Candy 2.5D glossy lighting
  if (dHeart < 0.05) {
    vec2 normal2D = normalize(vec2(dFdx(dHeart), dFdy(dHeart)) + 1e-5);
    vec3 n = normalize(vec3(-normal2D * (1.0 - smoothstep(-0.2, 0.0, dHeart)), 0.6));
    vec3 light = normalize(vec3(cos(t), 0.8, 1.0));
    float diff = max(dot(n, light), 0.0);
    float spec = pow(max(dot(reflect(-light, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    vec3 heartCol = mix(vec3(1.0, 0.2, 0.55), vec3(1.0, 0.65, 0.85), -dHeart * 4.0);
    col = (heartCol * (diff * 0.7 + 0.4) + vec3(spec * 1.2)) * smoothstep(0.05, 0.0, dHeart);
  }
  col += vec3(1.0, 0.3, 0.6) * exp(-max(dHeart, 0.0) * 20.0) * 0.8;

  // Orbiting crisp stars & sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = t + fi * 1.570796;
    vec2 starPos = vec2(cos(ang), sin(ang) * 0.75) * 0.48;
    float dS = sdStar(uv - starPos, 0.08);
    float spark = smoothstep(0.015, -0.01, dS);
    vec3 starColor = 0.5 + 0.5 * cos(fi * 1.5 + hueShift * 6.28 + vec3(0.0, 2.0, 4.0));
    col += starColor * spark * 1.5;
    col += starColor * exp(-max(dS, 0.0) * 35.0) * sparkleGlow;
  }

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
