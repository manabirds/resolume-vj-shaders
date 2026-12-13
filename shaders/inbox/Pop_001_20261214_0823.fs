/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "bubbleCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.15, "MAX": 0.7 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355339;
  }
  return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float n, float m) {
  float an = 3.141593 / n;
  float en = 3.141593 / m;
  vec2 acs = vec2(cos(an), sin(an));
  vec2 ecs = vec2(cos(en), sin(en));
  float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
  p = length(p) * vec2(cos(bn), abs(sin(bn)));
  p -= r * acs;
  p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
  return length(p) * sign(p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;
  float bounce = pow(0.5 + 0.5 * sin(t * 2.0 + phase * 6.2831853), 2.0) * (0.6 + 0.4 * audioBass);

  vec3 col = vec3(0.02, 0.0, 0.04);
  
  // Background bokeh bubbles
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    vec2 bPos = vec2(sin(t + fi * 1.2) * 0.7, cos(t * 0.8 + fi * 1.5) * 0.45);
    float bDist = length(uv - bPos);
    float bGlow = 0.025 / (bDist * bDist + 0.04) * bubbleCount;
    col += hsv(0.8 + fi * 0.1 + hueShift, 0.7, 0.8) * bGlow * 0.25;
  }

  // Central Plump Candy Heart with 3D Gloss
  vec2 hUV = uv / (heartScale * (1.0 + bounce * 0.15));
  hUV.y += 0.25;
  float dH = sdHeart(hUV);
  if (dH < 0.0) {
    vec3 norm = normalize(vec3(dFdx(dH), dFdy(dH), 0.35));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * glossIntensity;
    vec3 candyColor = hsv(0.95 + hueShift, 0.85, 1.0);
    col = candyColor * (diff * 0.6 + 0.4) + vec3(spec * 1.5);
  } else {
    col += hsv(0.95 + hueShift, 0.9, 1.0) * (0.015 / (dH + 0.03)) * glossIntensity;
  }

  // Orbiting 5-point Star
  vec2 sPos = vec2(cos(t * 1.5) * 0.6, sin(t * 1.5) * 0.35);
  float dStar = sdStar(uv - sPos, 0.12, 5.0, 2.5);
  if (dStar < 0.0) {
    col += hsv(0.14 + hueShift, 0.9, 1.0) * 1.5;
  } else {
    col += hsv(0.14 + hueShift, 0.9, 1.0) * (0.008 / (dStar + 0.02));
  }

  // 4-point Diamond Twinkle Sparkle
  vec2 spUV = uv - vec2(sin(t * sparkleSpeed) * 0.4, cos(t * sparkleSpeed) * 0.4);
  float sparkle = 0.005 / (abs(spUV.x * spUV.y) + 0.002);
  col += vec3(1.0, 0.9, 0.8) * sparkle * 0.3;

  gl_FragColor = vec4(col, 1.0);
}
