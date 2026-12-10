/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glossStrength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bubbleIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "rotationTwist", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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

float sdDiamond(vec2 p, float s) {
  vec2 q = abs(p);
  return (q.x + q.y - s) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Center rotation twist
  float a = (t * 0.2 + beatPulse * 0.1) * rotationTwist;
  mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
  vec2 pRot = rot * uv;
  
  vec3 col = vec3(0.0);
  
  // 1. Floating Candy Bubbles & Bokeh (background layer inside pure black scene)
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float bSpeed = 0.4 + fi * 0.15;
    vec2 bPos = vec2(
      sin(t * bSpeed + fi * 1.5) * 0.6,
      fract(t * bSpeed * 0.5 + fi * 0.3) * 2.2 - 1.1
    );
    float bRadius = 0.06 + 0.03 * sin(fi * 3.0);
    float dCirc = length(uv - bPos) - bRadius;
    if (dCirc < 0.05) {
      vec3 bCol = hsv2rgb(vec3(fract(hueShift + fi * 0.15 + t * 0.05), 0.7, 0.9));
      float bShade = smoothstep(0.05, -0.02, dCirc);
      float bRim = smoothstep(0.01, -0.01, abs(dCirc) - 0.01);
      col += (bCol * bShade * 0.4 + vec3(1.0) * bRim * 0.6) * bubbleIntensity;
    }
  }
  
  // 2. Central Glossy 2.5D Heart
  vec2 hUV = pRot / (heartScale * (1.0 + 0.25 * beatPulse));
  hUV.y += 0.22;
  float dH = sdHeart(hUV);
  
  if (dH < 0.06) {
    vec3 basePink = primaryColor.rgb * hsv2rgb(vec3(hueShift, 0.2, 1.0));
    float depth = clamp(dH / -0.25, 0.0, 1.0);
    vec3 norm = normalize(vec3(dFdx(dH), dFdy(dH), -0.02 - depth * 0.05));
    vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t * 1.5), -1.0));
    
    float diff = max(dot(-norm, lightDir), 0.0);
    vec3 halfV = normalize(lightDir + vec3(0.0, 0.0, -1.0));
    float spec = pow(max(dot(-norm, halfV), 0.0), 32.0) * glossStrength;
    float rim = pow(1.0 - abs(norm.z), 2.5) * 0.9;
    
    float shapeMask = smoothstep(0.01, -0.01, dH);
    vec3 heartCol = mix(basePink * 0.7, basePink * 1.3, diff) + vec3(1.0, 0.9, 0.95) * spec + vec3(1.0, 0.5, 0.8) * rim;
    col = mix(col, heartCol, shapeMask);
  }
  
  // 3. Orbiting Pop Stars
  for (int j = 0; j < 4; j++) {
    float fj = float(j);
    float starAng = t * 0.8 + fj * 1.5707963;
    float starDist = 0.5 + 0.08 * sin(t * 2.0 + fj);
    vec2 sPos = vec2(cos(starAng), sin(starAng)) * starDist;
    vec2 sUV = uv - sPos;
    float sa = -t * 1.5 + fj;
    mat2 sRot = mat2(cos(sa), -sin(sa), sin(sa), cos(sa));
    float dStar = sdStar5(sRot * sUV, 0.09, 0.45);
    
    if (dStar < 0.02) {
      vec3 starColor = hsv2rgb(vec3(fract(hueShift + 0.15 + fj * 0.25), 0.8, 1.0));
      float sMask = smoothstep(0.005, -0.005, dStar);
      float sSpec = smoothstep(0.02, -0.02, dStar) * 0.6;
      col = mix(col, starColor + vec3(sSpec), sMask);
    }
    col += hsv2rgb(vec3(fract(hueShift + 0.15 + fj * 0.25), 0.5, 1.0)) * (0.015 / (abs(dStar) + 0.04));
  }
  
  // 4. Twinkling Diamond Sparkles
  for (int k = 0; k < 6; k++) {
    float fk = float(k);
    vec2 spPos = vec2(sin(fk * 2.1 + t * 0.6) * 0.75, cos(fk * 3.4 + t * 0.7) * 0.5);
    float spSize = (0.04 + 0.02 * sin(t * 4.0 + fk * 1.7)) * sparkleDensity * (1.0 + audioHigh);
    float dDia = sdDiamond(uv - spPos, spSize);
    
    float spGlow = 0.006 / (max(dDia, 0.0) + 0.015);
    vec3 spCol = hsv2rgb(vec3(fract(hueShift + 0.5 + fk * 0.16), 0.4, 1.0));
    col += spCol * spGlow * (0.6 + 0.4 * sin(t * 5.0 + fk * 3.0));
  }
  
  // Vibrant Pop Tone Mapping & Crisp High-Contrast Alpha (Layer 3 Screen/Add)
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}