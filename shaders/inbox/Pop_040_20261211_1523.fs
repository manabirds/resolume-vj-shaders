/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bright Candy Hearts & 3D Sparkles Pop VJ Visual",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "popBounce", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "candyColorA", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.6, 1.0] },
    { "NAME": "candyColorB", "TYPE": "color", "DEFAULT": [0.2, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float n, float m) {
  float an = 3.14159265 / n;
  float en = 3.14159265 / m;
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
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopTime = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass) * popBounce;

  vec3 col = vec3(0.0);
  float scale = (1.0 + beat * 0.25) * heartScale;
  vec2 p = uv / scale;
  p.y += 0.15;

  float dHeart = sdHeart(vec2(p.x * 1.5, p.y * 1.5 - 0.2));
  if (dHeart < 0.2) {
    vec2 grad = vec2(dFdx(dHeart), dFdy(dHeart)) * 20.0;
    vec3 norm = normalize(vec3(-grad, 0.7));
    vec3 light = normalize(vec3(0.5, 0.8, 1.0));
    float diff = max(dot(norm, light), 0.0);
    float spec = pow(max(dot(norm, normalize(light + vec3(0.0, 0.0, 1.0))), 0.0), 24.0);
    float rim = pow(1.0 - max(dot(norm, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
    vec3 heartCol = mix(candyColorA.rgb, candyColorB.rgb, 0.5 + 0.5 * sin(loopTime + hueShift * 6.2831853));
    col += (heartCol * (diff * 0.7 + 0.4) + spec * 1.2 + rim * 0.5) * smoothstep(0.02, -0.02, dHeart);
  }
  col += candyColorA.rgb * smoothstep(0.2, 0.0, abs(dHeart)) * 0.6 * glowIntensity;

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = loopTime + fi * 1.5707963;
    vec2 orbit = vec2(cos(ang), sin(ang * 1.5)) * (0.55 + 0.1 * sin(loopTime * 2.0 + fi));
    vec2 sp = uv - orbit;
    float dStar = sdStar(sp, 0.08, 5.0, 2.5);
    float starFill = smoothstep(0.01, -0.01, dStar);
    vec3 starCol = mix(candyColorB.rgb, vec3(1.0, 0.9, 0.3), mod(fi, 2.0));
    col += starCol * starFill * 1.2;
    col += starCol * smoothstep(0.12, 0.0, abs(dStar)) * 0.8 * glowIntensity;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
