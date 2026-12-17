/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Hearts and Twinkling Diamonds for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bubbleCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  vec2 q = abs(p);
  return (q.x + q.y) - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float tLoop = loopProgress * 6.2831853;

  float beatHop = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.18 + audioBass * 0.25;
  vec2 heartUV = uv;
  heartUV.y -= (-0.05 + beatHop);
  heartUV /= (pulseSize * (1.0 + beatHop));
  heartUV.y = -heartUV.y + 0.45;

  float dHeart = sdHeart(heartUV);
  vec3 n = normalize(vec3(heartUV.x, -heartUV.y, 0.5));
  vec3 lDir = normalize(vec3(0.5 * cos(tLoop), 0.6, 0.8));
  float diff = max(dot(n, lDir), 0.0);
  vec3 h = normalize(lDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(n, h), 0.0), 32.0) * candyGloss;
  float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);

  vec3 candyPink = vec3(1.0, 0.25, 0.65);
  vec3 candyWhite = vec3(1.0, 1.0, 1.0);
  vec3 heartColor = mix(candyPink * (0.6 + 0.6 * diff), candyWhite, spec) + candyPink * rim * 0.8;
  float heartMask = smoothstep(0.015, 0.0, dHeart);
  vec3 finalColor = heartColor * heartMask;

  int bCount = int(bubbleCount);
  for (int i = 0; i < 16; i++) {
    if (i >= bCount) break;
    float fi = float(i);
    float orbit = tLoop + fi * (6.2831853 / float(bCount));
    float dist = 0.42 + 0.08 * sin(tLoop * 2.0 + fi);
    vec2 spPos = vec2(cos(orbit), sin(orbit) * 0.7) * dist;

    float dSparkle = sdStar(uv - spPos, 0.04);
    float spGlow = exp(-max(dSparkle, 0.0) * 45.0) * (0.8 + 0.4 * sin(tLoop * 4.0 + fi));
    vec3 spColor = mix(vec3(1.0, 0.85, 0.2), vec3(0.2, 0.9, 1.0), fract(fi * 0.35));
    finalColor += spColor * spGlow;
  }

  if (hueShift > 0.001) {
    float a = hueShift * 6.2831853;
    mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
    finalColor.rg = rot * finalColor.rg;
    finalColor = abs(finalColor);
  }

  float luma = max(finalColor.r, max(finalColor.g, finalColor.b));
  finalColor *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), alpha);
}
