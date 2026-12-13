/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.6, 1.0] },
    { "NAME": "glossSpecular", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bounceRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  vec2 ap = abs(p);
  return (ap.x + ap.y) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float bounce = abs(sin(t * bounceRate)) * 0.12 + beat * 0.15;
  vec2 hp = (uv - vec2(0.0, -0.05 + bounce)) / (heartScale * (1.0 + beat * 0.2));
  hp.y = -hp.y + 0.25;

  float d = sdHeart(hp);
  vec2 eps = vec2(0.005, 0.0);
  vec3 n = normalize(vec3(sdHeart(hp + eps.xy) - sdHeart(hp - eps.xy), sdHeart(hp + eps.yx) - sdHeart(hp - eps.yx), 0.08));

  vec3 lightDir = normalize(vec3(cos(t) * 0.6, 0.6, 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  float spec = pow(max(dot(n, halfDir), 0.0), 30.0) * glossSpecular;
  float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 2.0);

  vec3 heartCol = candyColor.rgb * (0.8 + rim * 0.5) + vec3(1.0, 0.95, 0.98) * spec;
  float heartFill = smoothstep(0.02, -0.02, d);

  float starDist = sdStar(uv - vec2(cos(t) * 0.6, sin(t) * 0.4), 0.12);
  float starGlow = 0.015 / (abs(starDist) + 0.015) * sparkleGlow;

  vec3 col = heartCol * heartFill + vec3(1.0, 0.85, 0.3) * starGlow;
  col = col / (1.0 + col * 0.35);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
