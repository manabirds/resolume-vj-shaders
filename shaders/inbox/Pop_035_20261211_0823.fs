/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "bounceStrength", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.25 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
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
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bounce = abs(sin(loopT * 2.0)) * bounceStrength + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.05 + audioBass * 0.1);
  
  vec2 hUV = (uv - vec2(0.0, -0.05 + bounce)) / (0.42 * heartScale);
  hUV.y = -hUV.y;
  float dH = sdHeart(hUV);
  
  vec3 col = vec3(0.03, 0.02, 0.06);
  
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float ang = fi * 1.047 + loopT * 0.5;
    vec2 bPos = vec2(cos(ang), sin(ang)) * (0.35 + sin(loopT + fi) * 0.08);
    float bDist = length(uv - bPos) - 0.08;
    float bGlow = smoothstep(0.02, -0.02, bDist);
    vec3 bCol = 0.5 + 0.5 * cos(fi * 1.2 + vec3(0.0, 2.0, 4.0) + hueShift * 6.28);
    col += bCol * bGlow * 0.45;
  }
  
  if (dH < 0.05) {
    vec3 N = normalize(vec3(dFdx(dH), dFdy(dH), 0.035));
    vec3 L = normalize(vec3(cos(loopT), sin(loopT), 1.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    float spec = pow(max(dot(N, H), 0.0), 36.0) * candyGloss;
    float rim = pow(1.0 - max(dot(N, V), 0.0), 2.2);
    
    vec3 candyCol = mix(vec3(1.0, 0.15, 0.5), vec3(1.0, 0.7, 0.2), uv.y + 0.5 + sin(hueShift * 6.283) * 0.2);
    col = mix(col, candyCol + spec + rim * vec3(1.0, 0.8, 0.9), smoothstep(0.005, -0.005, dH));
  }
  
  for (int j = 0; j < 4; j++) {
    float fj = float(j);
    float sAng = fj * 1.57 + loopT;
    vec2 sPos = vec2(cos(sAng * 1.3), sin(sAng * 0.9)) * 0.38;
    mat2 sRot = mat2(cos(sAng * 2.0), -sin(sAng * 2.0), sin(sAng * 2.0), cos(sAng * 2.0));
    float dStar = sdStar5(sRot * (uv - sPos), 0.05 * sparkleCount, 0.45);
    col += vec3(1.0, 0.95, 0.4) * smoothstep(0.006, -0.006, dStar);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
