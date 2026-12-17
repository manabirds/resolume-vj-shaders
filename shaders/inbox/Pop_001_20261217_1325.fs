/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float dot2(in vec2 v) { return dot(v,v); }
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot2(p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(min(dot2(p - vec2(0.0, 1.0)), dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float bounce = abs(sin(t * 2.0)) * 0.08;
  vec2 hUv = (uv - vec2(0.0, -0.1 + bounce)) / heartSize;
  hUv.y = -hUv.y;
  
  float d = sdHeart(hUv);
  vec3 col = vec3(0.0);
  
  if (d < 0.0) {
    vec2 eps = vec2(0.01, 0.0);
    vec3 norm = normalize(vec3(sdHeart(hUv + eps.xy) - sdHeart(hUv - eps.xy),
                               sdHeart(hUv + eps.yx) - sdHeart(hUv - eps.yx), 0.2));
    vec3 light = normalize(vec3(0.5, 0.8, 1.0));
    float diff = max(dot(norm, light), 0.0);
    float spec = pow(max(dot(reflect(-light, norm), vec3(0,0,1)), 0.0), 16.0) * glossiness;
    vec3 basePink = vec3(1.0, 0.2, 0.55);
    col = basePink * (0.6 + 0.4 * diff) + vec3(1.0, 0.8, 0.9) * spec;
  }
  
  vec2 sUv = abs(uv - vec2(0.35 * cos(t), 0.35 * sin(t)));
  float star = 0.012 / (sUv.x * sUv.y + 0.0006);
  col += vec3(1.0, 0.9, 0.4) * star * sparkleGlow * (1.0 + audioHigh * 1.5);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
