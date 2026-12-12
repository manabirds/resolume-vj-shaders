/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twinkleDensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.5, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float n, float m) {
  float an = 3.1415927 / n;
  float en = 3.1415927 / m;
  vec2 acs = vec2(cos(an), sin(an));
  vec2 ecs = vec2(cos(en), sin(en));
  float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
  p = length(p) * vec2(cos(bn), abs(sin(bn)));
  p -= r * acs;
  p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
  return length(p) * sign(p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 hUv = uv / (heartScale * (1.0 + 0.2 * beat));
  hUv.y -= 0.1 + sin(t) * 0.05;
  hUv.y = -hUv.y;
  float dH = sdHeart(hUv * 1.6);

  vec2 lightDir = normalize(vec2(-0.5, 0.8));
  vec2 nH = normalize(vec2(dFdx(dH), dFdy(dH)) + 0.0001);
  float diffH = max(dot(nH, lightDir), 0.0);
  float specH = pow(max(dot(reflect(-lightDir, nH), vec2(0.0, 1.0)), 0.0), 24.0) * specularGloss;

  float maskH = 1.0 - smoothstep(0.0, 0.02, dH);
  vec3 hBase = heartColor.rgb * (0.6 + diffH * 0.4) + vec3(specH);

  vec3 col = vec3(0.0);
  col += hBase * maskH;
  col += heartColor.rgb * (0.04 / (abs(dH) + 0.08)) * (0.6 + beat * 0.6);

  vec2 sUv = uv + vec2(sin(t * 2.0) * 0.4, cos(t * 2.0) * 0.3);
  float dStar = sdStar(sUv, 0.12 * twinkleDensity, 4.0, 2.5);
  float maskS = 1.0 - smoothstep(0.0, 0.015, dStar);
  col += sparkleColor.rgb * maskS * 1.5;
  col += sparkleColor.rgb * (0.02 / (abs(dStar) + 0.04)) * (0.8 + 0.5 * sin(t * 4.0));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
