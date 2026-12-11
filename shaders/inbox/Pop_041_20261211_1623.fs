/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 1.0 },
    { "NAME": "starSparkle", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bokehDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.353553;
  }
  return sqrt(max(dot(p, p), dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r) {
  float a = atan(p.y, p.x);
  float rad = length(p);
  float star = r * (0.6 + 0.4 * cos(a * 4.0));
  return rad - star;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec3 col = vec3(0.0);
  
  // Central Bouncing Glossy Heart
  vec2 hUV = uv / (heartScale + beat * 0.08);
  hUV.y -= 0.1 + sin(t) * 0.05;
  
  // Exact Heart 2D SDF
  vec2 hp = hUV * 2.0;
  hp.x = abs(hp.x);
  float dHeart = (length(hp - vec2(0.5, 0.5)) - 0.5);
  if (hp.y < 0.5) dHeart = max(hp.x + hp.y - 1.0, -hp.y - 0.5);
  
  // 2.5D glossy candy normal lighting
  vec3 N = normalize(vec3(hUV.x, hUV.y, max(0.01, 0.4 - length(hUV))));
  vec3 L = normalize(vec3(0.4, 0.6, 0.8));
  vec3 H = normalize(L + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(N, H), 0.0), 36.0) * glossiness;
  
  vec3 candyPink = vec3(1.0, 0.15, 0.55);
  float heartMask = smoothstep(0.01, 0.0, dHeart);
  col += (candyPink * (0.6 + 0.4 * max(dot(N, L), 0.0)) + vec3(1.0) * spec) * heartMask;
  
  // 4-Point Twinkling Diamond Stars
  for(float i = 0.0; i < 5.0; i += 1.0) {
    float a = i * 1.2566 + t * 0.5;
    vec2 starPos = vec2(cos(a), sin(a)) * (0.65 + 0.1 * sin(t * 2.0 + i));
    float dS = sdStar(uv - starPos, 0.06 * (0.8 + 0.4 * sin(t * 3.0 + i)));
    float starBeam = 0.005 / (max(dS, 0.001) + 0.004) * starSparkle;
    vec3 starCol = vec3(1.0, 0.9, 0.3);
    col += starCol * starBeam;
  }
  
  // Strict Layer 3 Alpha rule (max channel)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
