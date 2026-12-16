/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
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

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.0);
  
  // Central Plump Candy Heart with 2.5D Shading
  float hScale = (0.38 + 0.06 * beatPulse) * heartScale;
  vec2 hUv = uv - vec2(0.0, -0.05 + 0.04 * sin(tLoop));
  hUv.x += 0.02 * sin(tLoop * 2.0);
  float dHeart = sdHeart(hUv / hScale + vec2(0.0, 0.45)) * hScale;
  
  if (dHeart < 0.08) {
    float depth = sqrt(max(0.0, 1.0 - pow(max(0.0, dHeart + 0.08) / 0.08, 2.0)));
    vec2 grad = vec2(dHeart - sdHeart((hUv + vec2(0.005, 0.0)) / hScale + vec2(0.0, 0.45)) * hScale,
                     dHeart - sdHeart((hUv + vec2(0.0, 0.005)) / hScale + vec2(0.0, 0.45)) * hScale) / 0.005;
    vec3 N = normalize(vec3(grad, depth * 0.8 + 0.2));
    vec3 L = normalize(vec3(cos(tLoop), sin(tLoop), 1.2));
    vec3 V = vec3(0.0, 0.0, 1.0);
    
    float diff = max(dot(N, L), 0.0);
    vec3 H = normalize(L + V);
    float spec = pow(max(dot(N, H), 0.0), 24.0 * specularGloss);
    float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
    
    vec3 baseCol = hsv2rgb(vec3(fract(hueShift + 0.95), 0.8, 1.0)) * primaryColor.rgb;
    vec3 heartColor = baseCol * (0.4 + 0.6 * diff) + vec3(1.0, 0.9, 0.95) * spec * 1.2 + vec3(1.0, 0.4, 0.8) * rim;
    float alphaShape = smoothstep(0.01, -0.01, dHeart);
    col += heartColor * alphaShape;
  }
  
  // Orbiting Candy Stars and Diamond Sparkles
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float ang = tLoop + fi * 1.04719755;
    float rad = 0.52 + 0.1 * sin(tLoop * 2.0 + fi);
    vec2 starPos = vec2(cos(ang), sin(ang) * 0.75) * rad;
    vec2 sUv = uv - starPos;
    
    float starRot = -tLoop * 2.0 + fi;
    mat2 rot = mat2(cos(starRot), -sin(starRot), sin(starRot), cos(starRot));
    float dStar = sdStar5(rot * sUv, 0.08, 0.45);
    float starGlow = exp(-max(dStar, 0.0) * 18.0) * glowIntensity;
    vec3 sCol = hsv2rgb(vec3(fract(hueShift + fi * 0.16 + 0.15), 0.85, 1.0));
    col += sCol * (smoothstep(0.008, -0.008, dStar) + starGlow * 0.8);
  }
  
  // Twinkling Diamond Sparkles
  if (sparkleDensity > 0.1) {
    for (int j = 0; j < 8; j++) {
      float fj = float(j);
      float spAng = fj * 0.785398 + tLoop * 0.5;
      vec2 spPos = vec2(sin(spAng * 1.3), cos(spAng * 1.7)) * 0.65;
      vec2 dUv = abs(uv - spPos);
      float crossGlow = (exp(-dUv.x * 35.0) * exp(-dUv.y * 3.0) + exp(-dUv.y * 35.0) * exp(-dUv.x * 3.0));
      float twinkle = pow(0.5 + 0.5 * sin(tLoop * 4.0 + fj * 2.1), 3.0) * sparkleDensity;
      col += vec3(1.0, 0.95, 0.8) * crossGlow * twinkle * 0.4;
    }
  }
  
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
