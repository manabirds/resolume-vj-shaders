/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "starSpread", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 }
  ]
}*/
float dot2(in vec2 v) { return dot(v,v); }

float heartSDF(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot2(p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  return sqrt(min(dot2(p - vec2(0.00, 1.00)),
                  dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float starSDF(vec2 p, float r) {
  float a = atan(p.y, p.x) + 0.314159;
  float l = length(p);
  float f = cos(floor(0.5 + a / 1.2566) * 1.2566 - a) * l;
  return f - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  vec2 hUv = uv - vec2(0.0, sin(t * 2.0) * bounce);
  hUv.y += 0.18;
  float hDist = heartSDF(hUv / (heartScale * (1.0 + beat * 0.2)));

  float starDist = 1.0;
  for(int i = 0; i < 4; i++) {
    float fi = float(i);
    float sa = t + fi * 1.570796;
    vec2 sPos = vec2(cos(sa), sin(sa)) * starSpread;
    starDist = min(starDist, starSDF(uv - sPos, 0.05 + 0.02 * sin(t * 3.0 + fi)));
  }

  vec3 col = vec3(0.0);
  if (hDist < 0.05) {
    vec3 n = normalize(vec3(dFdx(hDist), dFdy(hDist), 0.05));
    float spec = pow(max(dot(reflect(vec3(0.0, 0.0, -1.0), n), normalize(vec3(-0.3, 0.5, 0.8))), 0.0), 20.0);
    vec3 candy = mix(vec3(1.0, 0.25, 0.6), vec3(1.0, 0.6, 0.1), hueShift);
    col = mix(candy, vec3(1.0), spec * candyGloss);
    col += vec3(1.0, 0.6, 0.8) * exp(-abs(hDist) * 30.0);
  }

  if (starDist < 0.03) {
    float starGlow = exp(-abs(starDist) * 40.0);
    col += vec3(1.0, 0.95, 0.4) * (starGlow + 0.5);
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
