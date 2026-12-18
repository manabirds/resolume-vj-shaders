/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartSize", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
#define PI 3.14159265359

mat2 rot2D(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdfHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdfStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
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
  float loopTime = mod(TIME * speed, 8.0) * (2.0 * PI / 8.0);
  float bounce = sin(loopTime * 2.0) * 0.06 + audioBass * 0.12;
  
  vec3 finalColor = vec3(0.0);
  
  // Orbiting stars
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float angle = loopTime + fi * (2.0 * PI / 5.0);
    vec2 starPos = vec2(cos(angle), sin(angle)) * (0.35 + sin(loopTime + fi) * 0.08);
    vec2 sUV = (uv - starPos) * rot2D(loopTime * 1.5 + fi);
    float dStar = sdfStar5(sUV * (4.5 / starDensity), 0.22, 0.45);
    float starFill = smoothstep(0.02, -0.02, dStar);
    float starGlow = exp(-max(dStar, 0.0) * 16.0);
    vec3 sCol = mix(secondaryColor.rgb, vec3(1.0, 0.95, 0.4), 0.5 + 0.5 * sin(fi + loopTime));
    finalColor += (sCol * starFill * 1.4 + sCol * starGlow * 0.7);
  }
  
  // Main Center Heart
  vec2 hUV = (uv - vec2(0.0, bounce)) / (heartSize * (1.0 + audioBass * 0.15));
  hUV.y = -hUV.y + 0.15; // align upright
  float dH = sdfHeart(hUV * 2.2);
  
  if (dH < 0.15) {
    float hMask = smoothstep(0.01, -0.01, dH);
    // 2.5D normal reconstruction
    float hNormalZ = sqrt(max(0.0, 0.15 * 0.15 - max(dH, 0.0) * max(dH, 0.0)));
    vec2 grad = vec2(dFdx(dH), dFdy(dH));
    vec3 N = normalize(vec3(-grad * 80.0, max(0.2, 1.0 - length(grad * 40.0))));
    vec3 lightDir = normalize(vec3(cos(loopTime), sin(loopTime), 0.8));
    
    float diff = max(dot(N, lightDir), 0.0);
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfV = normalize(lightDir + viewDir);
    float spec = pow(max(dot(N, halfV), 0.0), 32.0) * glossIntensity;
    float rim = pow(1.0 - max(dot(N, viewDir), 0.0), 3.0);
    
    vec3 baseHCol = mix(primaryColor.rgb, secondaryColor.rgb, hUV.y * 0.8 + 0.5);
    baseHCol = hsv2rgb(vec3(fract(hueShift + 0.9), 0.85, 1.0));
    vec3 hShaded = baseHCol * (0.4 + 0.6 * diff) + vec3(1.0) * spec + baseHCol * rim * 1.2;
    finalColor = mix(finalColor, hShaded, hMask);
  }
  
  // Sparkles around
  vec2 spUV = fract(uv * 5.0 + vec2(loopTime * 0.1, -loopTime * 0.15)) - 0.5;
  float sparkle = 0.02 / (length(spUV.x * spUV.y) + 0.006);
  sparkle *= smoothstep(0.8, 0.2, length(uv));
  finalColor += vec3(1.0, 0.9, 0.7) * sparkle * (0.3 + 0.7 * audioMed);

  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}
