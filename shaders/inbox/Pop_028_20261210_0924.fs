/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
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

float sdSparkle(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 1.5;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmount + audioBass * 0.35;
  
  vec3 col = vec3(0.0);
  vec2 lightDir = normalize(vec2(cos(lightAngle * 6.283), sin(lightAngle * 6.283)));
  
  // Orbiting Candy Gems
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float angle = fi * (6.2831853 / 7.0) + t * 0.35;
    float dist = 0.52 + 0.08 * sin(t * 1.2 + fi);
    vec2 pos = vec2(cos(angle), sin(angle)) * dist;
    vec2 p = (uv - pos) * rot(-angle * 0.5 + t * 0.5);
    p /= (gemScale * (1.0 + beatPulse * 0.2));
    
    float d = 0.0;
    float shapeType = mod(fi, 3.0);
    if (shapeType < 0.5) {
      vec2 hp = p * 2.8;
      hp.y += 0.2;
      d = sdHeart(hp) / 2.8;
    } else if (shapeType < 1.5) {
      d = sdStar5(p, 0.22, 0.45);
    } else {
      d = sdSparkle(p * rot(t * 1.5 + fi), 0.24);
    }
    
    if (d < 0.08) {
      float depth = clamp(-d * 12.0, 0.0, 1.0);
      vec2 normal = normalize(vec2(dFdx(d), dFdy(d)) + vec2(1e-5));
      float diff = max(dot(normal, lightDir), 0.0);
      float spec = pow(max(dot(reflect(vec3(0.0, 0.0, -1.0), vec3(normal, depth * 1.5)), vec3(lightDir, 1.0)), 0.0), 16.0) * candyGloss;
      float rim = pow(1.0 - depth, 2.5) * 1.5;
      
      vec3 baseCol = hsv2rgb(vec3(fract(hueShift + fi * 0.14 + t * 0.05), 0.85, 1.0));
      vec3 gemCol = baseCol * (0.4 + 0.6 * diff) + vec3(1.0) * spec + baseCol * rim;
      col = mix(col, gemCol, smoothstep(0.015, -0.015, d));
      col += baseCol * exp(-abs(d) * 35.0) * 0.4; // Soft neon halo
    }
  }
  
  // Center Pulsing Mega Gem
  vec2 centerP = uv / (gemScale * (1.0 + beatPulse * 0.35));
  centerP = centerP * rot(sin(t * 0.5) * 0.2);
  vec2 hp = centerP * 2.2;
  hp.y += 0.2;
  float centerD = sdHeart(hp) / 2.2;
  if (centerD < 0.1) {
    float depth = clamp(-centerD * 10.0, 0.0, 1.0);
    vec2 normal = normalize(vec2(dFdx(centerD), dFdy(centerD)) + vec2(1e-5));
    float diff = max(dot(normal, lightDir), 0.0);
    float spec = pow(max(dot(reflect(vec3(0.0, 0.0, -1.0), vec3(normal, depth * 1.8)), vec3(lightDir, 1.0)), 0.0), 20.0) * candyGloss * 1.2;
    float rim = pow(1.0 - depth, 2.0) * 1.8;
    
    vec3 baseCol = hsv2rgb(vec3(fract(hueShift + 0.95 + beatPulse * 0.15), 0.8, 1.0));
    vec3 gemCol = baseCol * (0.5 + 0.5 * diff) + vec3(1.0) * spec + baseCol * rim;
    col = mix(col, gemCol, smoothstep(0.02, -0.02, centerD));
    col += baseCol * exp(-abs(centerD) * 20.0) * 0.6;
  }
  
  // Twinkling Diamond Dust & Bokeh Background Elements
  vec2 grid = fract(uv * 7.0 * sparkleDensity + vec2(0.0, t * 0.4)) - 0.5;
  float sparkleD = sdSparkle(grid * rot(t * 2.0), 0.12);
  float sparkleGlow = exp(-sparkleD * 18.0) * clamp(sin(t * 4.0 + uv.x * 10.0 + uv.y * 10.0), 0.0, 1.0);
  vec3 sparkleCol = hsv2rgb(vec3(fract(hueShift + uv.x * 0.2 + t * 0.1), 0.6, 1.0));
  col += sparkleCol * sparkleGlow * (0.7 + audioHigh * 0.6);
  
  col = clamp(col, 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}