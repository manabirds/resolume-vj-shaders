/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Hearts and Twinkling Pop Stars",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  vec2 hUV = uv / (heartScale * (1.0 + beat * 0.18));
  hUV.y -= 0.12;
  float hDist = sdHeart(hUV * 1.6);

  float eps = 0.004;
  vec2 hGrad = vec2(
    sdHeart((hUV + vec2(eps, 0.0)) * 1.6) - sdHeart((hUV - vec2(eps, 0.0)) * 1.6),
    sdHeart((hUV + vec2(0.0, eps)) * 1.6) - sdHeart((hUV - vec2(0.0, eps)) * 1.6)
  );
  vec3 n = normalize(vec3(-hGrad, eps * 2.0));
  vec3 lightDir = normalize(vec3(cos(ang) * 0.5 - 0.3, sin(ang) * 0.5 + 0.6, 0.7));
  float diff = clamp(dot(n, lightDir), 0.0, 1.0);
  float spec = pow(clamp(dot(n, normalize(lightDir + vec3(0.0, 0.0, 1.0))), 0.0, 1.0), 24.0 * glossiness) * 2.0;
  float rim = pow(1.0 - clamp(dot(n, vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 3.0);

  float heartMask = smoothstep(0.01, 0.0, hDist);
  vec3 candyCol = heartColor.rgb * (diff * 0.7 + 0.4) + vec3(1.0) * spec + vec3(1.0, 0.8, 0.9) * rim;

  float starField = 0.0;
  for (float i = 0.0; i < 6.0; i++) {
    float sAngle = ang + i * 1.0471975;
    vec2 sPos = vec2(cos(sAngle), sin(sAngle)) * (0.65 + 0.1 * sin(ang * 2.0 + i));
    float sDist = sdStar(uv - sPos, 0.06 + 0.02 * sin(ang * 3.0 + i), 5.0, 2.5);
    starField += smoothstep(0.01, 0.0, sDist) * (1.0 + beat * 0.8);
  }

  vec3 bgCol = mix(vec3(0.12, 0.05, 0.18), vec3(0.35, 0.1, 0.3), uv.y + 0.5);
  vec3 col = mix(bgCol, candyCol, heartMask);
  col += vec3(1.0, 0.9, 0.3) * starField * glowIntensity;
  col += heartColor.rgb * exp(-abs(hDist) * 8.0) * 0.5 * glowIntensity;

  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
