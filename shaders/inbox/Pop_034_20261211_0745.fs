/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bright, glossy 2.5D pop candy hearts and twinkling star sparkles",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glossStrength", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.65, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.3, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  vec2 k1 = vec2(0.809016994, -0.587785252);
  vec2 k2 = vec2(-k1.x, k1.y);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = vec2(-0.309016994, 0.951056516) * r;
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, 1.0);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.25;

  vec2 heartP = (uv - vec2(0.0, 0.05)) * (2.8 / heartScale) / (1.0 + beat * 0.3);
  heartP.y = -heartP.y + 0.2;
  float dH = sdHeart(heartP);

  vec3 col = vec3(0.0);
  if (dH < 0.05) {
    float depth = sqrt(max(0.001, 0.05 - dH));
    vec3 N = normalize(vec3(-dFdx(depth) * 50.0, -dFdy(depth) * 50.0, 1.0));
    vec3 L = normalize(vec3(cos(tLoop) * 0.6, 0.8, 1.0));
    vec3 H = normalize(L + vec3(0.0, 0.0, 1.0));

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 30.0) * glossStrength * 2.0;
    float rim = pow(1.0 - max(dot(N, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);

    vec3 hBase = heartColor.rgb * (diff * 0.7 + 0.35) + vec3(rim * 0.4) + vec3(spec);
    col = mix(col, hBase, smoothstep(0.01, -0.01, dH));
  }

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = fi * 1.5707963 + tLoop * 0.4;
    vec2 sPos = vec2(cos(ang), sin(ang)) * (0.35 + 0.05 * sin(tLoop + fi));
    vec2 pStar = uv - sPos;
    float dS = sdStar(pStar, 0.045 + beat * 0.02);
    float starGlow = (0.003 * sparkleGlow) / (max(dS, 0.001) + 0.005);
    col += sparkleColor.rgb * starGlow * (0.7 + 0.3 * sin(tLoop * 2.0 + fi));
  }

  float h = fract(hueShift);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * rainbow, 0.2);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
