/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Hearts & Sparkle Stars Pop Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "heartBounce", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 },
    { "NAME": "glossPower", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.2, 1.0] }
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

float sdSparkle(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.4;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  vec3 finalCol = vec3(0.0);
  
  // Central Bouncing Glossy Candy Heart
  vec2 hUV = uv;
  hUV.y -= sin(t) * heartBounce;
  float hScale = 1.6 + beat * 0.25;
  vec2 pHeart = (hUV + vec2(0.0, 0.22)) * hScale;
  float dH = sdHeart(pHeart);
  
  // 2.5D normal highlight for candy plumpness
  float eps = 0.008;
  float dHx = sdHeart(pHeart + vec2(eps, 0.0)) - sdHeart(pHeart - vec2(eps, 0.0));
  float dHy = sdHeart(pHeart + vec2(0.0, eps)) - sdHeart(pHeart - vec2(0.0, eps));
  vec3 hNorm = normalize(vec3(-dHx, -dHy, eps * 6.0));
  
  vec3 lightDir = normalize(vec3(0.5, 0.6, 0.8));
  vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float hDiff = max(dot(hNorm, lightDir), 0.0);
  float hSpec = pow(max(dot(hNorm, halfV), 0.0), glossPower);
  
  vec3 hCol = heartColor.rgb;
  if (hueShift > 0.01) {
    hCol = mix(hCol, hCol.gbr, hueShift);
  }
  
  vec3 candyCol = hCol * (hDiff * 0.7 + 0.3) + vec3(hSpec * 1.1);
  float heartMask = smoothstep(0.015, -0.015, dH);
  float heartGlow = 0.03 / (max(dH, 0.0) + 0.03);
  
  finalCol += mix(vec3(0.0), candyCol, heartMask) + hCol * heartGlow * 0.4;
  
  // Surrounding 4-point twinkling stars
  for (float i = 0.0; i < 6.0; i += 1.0) {
    float ang = i * (6.2831853 / 6.0) + t * 0.4;
    float dist = 0.55 + sin(t + i) * 0.08;
    vec2 sPos = vec2(cos(ang), sin(ang)) * dist;
    vec2 sUV = uv - sPos;
    float sRot = t * 1.5 + i;
    sUV = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot)) * sUV;
    
    float dStar = sdSparkle(sUV, 0.06 + beat * 0.02);
    float starGlow = 0.008 / (max(dStar, 0.001) + 0.008);
    finalCol += sparkleColor.rgb * starGlow * (0.8 + beat * 0.4) * glowIntensity;
  }
  
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.35;
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), alpha);
}
