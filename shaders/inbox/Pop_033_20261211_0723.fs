/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy candy hearts and stars bouncing with 2.5D specular highlights and pastel bokeh",
  "CREDIT": "VJ Shader Expert",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "bounceHeight", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "bubbleDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.55, 1.0] },
    { "NAME": "starColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.2, 1.0] },
    { "NAME": "bgColor", "TYPE": "color", "DEFAULT": [0.2, 0.05, 0.3, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.1 + 0.3 * audioBass);
  
  vec3 bg = bgColor.rgb + vec3(0.15, 0.1, 0.2) * sin(uv.y * 3.0 + t);
  
  vec3 col = bg;
  for (float i = 0.0; i < 8.0; i++) {
    float fi = i + 1.0;
    vec2 bPos = vec2(sin(t * 0.7 + fi * 2.1) * 0.6, cos(t * 0.5 + fi * 1.7) * 0.4);
    float bDist = length(uv - bPos);
    float bRad = 0.08 + 0.04 * sin(fi);
    float bAlpha = smoothstep(bRad, bRad - 0.04, bDist) * 0.45;
    col += vec3(0.5 + 0.5 * sin(fi), 0.7, 0.9) * bAlpha;
  }
  
  vec2 heartUV = uv - vec2(0.0, sin(t) * bounceHeight + beat * 0.05);
  heartUV.y += 0.15;
  float dH = sdHeart(heartUV * 2.8) / 2.8;
  
  if (dH < 0.0) {
    vec3 n = normalize(vec3(-dFdx(dH), -dFdy(dH), 0.08));
    vec3 lightDir = normalize(vec3(0.5, 0.8, 1.0));
    float diff = max(dot(n, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * candyGloss;
    float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 2.5);
    col = heartColor.rgb * (diff * 0.7 + 0.4) + vec3(1.0) * spec + vec3(1.0, 0.8, 0.9) * rim * 0.5;
  } else {
    col += heartColor.rgb * (0.015 / (dH + 0.015)) * 0.4;
  }
  
  vec2 starUV = uv - vec2(sin(t + 1.5) * 0.5, cos(t * 1.2) * 0.3);
  mat2 rotS = mat2(cos(t * 2.0), -sin(t * 2.0), sin(t * 2.0), cos(t * 2.0));
  float dS = sdStar5(rotS * starUV, 0.12, 0.45);
  if (dS < 0.0) {
    col = mix(col, starColor.rgb * 1.2, 0.9);
  } else {
    col += starColor.rgb * (0.008 / (dS + 0.01));
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
