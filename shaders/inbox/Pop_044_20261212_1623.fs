/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColorA", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "candyColorB", "TYPE": "color", "DEFAULT": [1.0, 0.8, 0.2, 1.0] }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float dot2(in vec2 v) { return dot(v,v); }
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot2(p - vec2(0.25, 0.75))) - 0.35355339;
  return sqrt(min(dot2(p - vec2(0.00, 1.00)), dot2(p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Plump Central Heart
  vec2 hUV = uv / (heartScale * (1.0 + beat * 0.12));
  hUV.y = -hUV.y + 0.28;
  float dH = sdHeart(hUV);

  // 2.5D normal & candy specular lighting
  vec2 eps = vec2(0.01, 0.0);
  float nX = sdHeart(hUV + eps.xy) - sdHeart(hUV - eps.xy);
  float nY = sdHeart(hUV + eps.yx) - sdHeart(hUV - eps.yx);
  vec3 normal = normalize(vec3(nX, -nY, 0.08));

  vec3 lightDir = normalize(vec3(cos(loopTime), sin(loopTime) * 0.5 + 0.5, 0.8));
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(normal, normalize(lightDir + vec3(0.0, 0.0, 1.0))), 0.0), 32.0);
  float rim = 1.0 - max(dot(normal, vec3(0.0, 0.0, 1.0)), 0.0);

  float heartMask = smoothstep(0.01, -0.01, dH);

  // Diamond sparkles orbiting around heart
  float sparkleAcc = 0.0;
  for (float i = 0.0; i < 6.0; i += 1.0) {
    float sAngle = i * (6.2831853 / 6.0) + loopTime * 0.5;
    float sRad = heartScale * 1.4 + sin(loopTime * 2.0 + i) * 0.08;
    vec2 spPos = vec2(cos(sAngle), sin(sAngle)) * sRad;
    vec2 spUV = uv - spPos;
    float dSpark = pow(abs(spUV.x), 0.5) + pow(abs(spUV.y), 0.5);
    sparkleAcc += 0.02 / (dSpark + 0.02);
  }

  vec3 colA = candyColorA.rgb;
  vec3 colB = candyColorB.rgb;
  if (hueShift > 0.0) {
    vec3 hA = rgb2hsv(colA); hA.x = fract(hA.x + hueShift); colA = hsv2rgb(hA);
    vec3 hB = rgb2hsv(colB); hB.x = fract(hB.x + hueShift); colB = hsv2rgb(hB);
  }

  vec3 candySurface = mix(colA, colB, clamp(hUV.y * 0.6 + 0.4, 0.0, 1.0));
  candySurface = candySurface * (0.6 + diff * 0.5) + vec3(1.0) * (spec * 0.85 + pow(rim, 3.0) * 0.4);

  vec3 col = candySurface * heartMask;
  col += colB * sparkleAcc * glowIntensity * 0.8;
  col += colA * (0.015 / (abs(dH) + 0.03)) * glowIntensity;

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
