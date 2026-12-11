/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "heartBounce", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "candyColor1", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.65, 1.0] },
    { "NAME": "candyColor2", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float dot2(in vec2 v) { return dot(v,v); }

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot2(p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot2(p - vec2(0.00, 1.00)),
                  dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  vec2 k1 = vec2(0.809016994375, -0.587785252292);
  vec2 k2 = vec2(-k1.x, k1.y);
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
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.5 + 0.5 * audioBass);

  vec2 p = uv / max(scale, 0.1);
  float bounceY = sin(t) * 0.08 + beat * 0.12 * heartBounce;
  vec2 hp = (p - vec2(0.0, bounceY * 0.5)) * vec2(1.0, -1.0) * 1.8 + vec2(0.0, 0.55);
  
  float dHeart = sdHeart(hp);
  vec3 col = vec3(0.0);
  
  // Glossy 3D Candy Heart
  if (dHeart < 0.08) {
    vec2 eps = vec2(0.005, 0.0);
    vec2 grad = normalize(vec2(sdHeart(hp + eps.xy) - sdHeart(hp - eps.xy),
                               sdHeart(hp + eps.yx) - sdHeart(hp - eps.yx)));
    vec3 norm = normalize(vec3(-grad, 0.8));
    vec3 lightDir = normalize(vec3(cos(t * 2.0) * 0.5, 0.7, 0.8));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    float rim = pow(1.0 - max(dot(norm, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
    
    vec3 baseCol = mix(candyColor1.rgb, candyColor2.rgb, hp.y * 0.8 + 0.2);
    col = baseCol * (diff * 0.6 + 0.4) + vec3(1.0) * spec * 0.8 + candyColor2.rgb * rim * 0.7;
    col *= smoothstep(0.04, -0.01, dHeart);
  }

  // Twinkling stars & sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float starAng = t + fi * 1.5707963;
    vec2 starPos = vec2(cos(starAng), sin(starAng * 2.0)) * (0.35 + fi * 0.06);
    vec2 sp = p - starPos;
    float dStar = sdStar5(sp, 0.08, 0.45);
    float starGlow = 0.008 / (max(dStar, 0.001) + 0.015) * sparkleGlow;
    vec3 starColor = mix(candyColor2.rgb, vec3(1.0, 0.95, 0.5), mod(fi, 2.0));
    col += starColor * starGlow;
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
