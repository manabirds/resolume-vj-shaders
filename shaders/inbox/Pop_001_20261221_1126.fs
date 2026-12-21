/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy pop hearts, stars and sparkles [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uBounce", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec3 col = vec3(0.0);
  vec2 pHeart = uv / uScale;
  pHeart.y -= sin(t * 2.0) * 0.08 * uBounce;
  pHeart.y += 0.15;
  float dH = sdHeart(pHeart * 2.2);
  
  if (dH < 0.08) {
    vec3 heartCol = mix(vec3(1.0, 0.2, 0.55), vec3(1.0, 0.5, 0.8), -dH * 8.0);
    vec2 lightDir = normalize(vec2(-0.5, 0.8));
    float spec = pow(max(0.0, 1.0 - length(pHeart - vec2(-0.12, 0.22)) * 3.5), 4.0) * uGloss;
    float rim = smoothstep(0.05, 0.0, abs(dH));
    col += heartCol * (1.0 + kick * 0.8) + spec * vec3(1.0) + rim * vec3(1.0, 0.8, 0.9) * 0.6;
  }
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = fi * 1.57079 + t * 0.8;
    vec2 starPos = vec2(cos(ang), sin(ang)) * (0.38 + 0.05 * sin(t * 3.0 + fi));
    vec2 pStar = uv - starPos;
    float rot = t * 1.2 + fi;
    mat2 R = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    float dS = sdStar5(R * pStar, 0.09, 0.45);
    float starAlpha = smoothstep(0.01, -0.01, dS);
    vec3 sCol = mix(vec3(1.0, 0.85, 0.2), vec3(0.3, 0.9, 1.0), float(i % 2));
    col += starAlpha * sCol * (1.2 + kick);
  }
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
