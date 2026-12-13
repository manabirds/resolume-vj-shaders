/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "bounceStrength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.55, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  return (p.x + p.y - r) * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float bounce = abs(sin(tLoop * 2.0)) * bounceStrength + (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass) * 0.15;

  // Centered bouncing heart coords
  vec2 pHeart = (uv - vec2(0.0, bounce * 0.2 - 0.05)) / (heartScale * (1.0 + bounce * 0.2));
  pHeart.y = -pHeart.y * 1.25; // Align SDF orientation
  float dH = sdHeart(pHeart);

  // 2.5D Glossy Candy Normal & Lighting
  vec2 eps = vec2(0.004, 0.0);
  float dHx = sdHeart((pHeart + eps.xy)) - dH;
  float dHy = sdHeart((pHeart + eps.yx)) - dH;
  vec3 n = normalize(vec3(-dHx, -dHy, 0.08));
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop) * 0.5 + 0.5, 0.6));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
  float rim = pow(1.0 - max(dot(n, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);

  float heartMask = smoothstep(0.01, -0.01, dH);
  vec3 candyCol = heartColor.rgb * (0.4 + 0.6 * diff) + vec3(1.0) * (spec * 0.9) + vec3(1.0, 0.7, 0.9) * rim * 0.8;

  // Twinkling background 4-point diamond sparkles
  vec3 stars = vec3(0.0);
  for (float i = 0.0; i < 6.0; i += 1.0) {
    float aOrb = tLoop + i * 1.047;
    float distOrb = 0.42 + sin(tLoop * 2.0 + i) * 0.08;
    vec2 sPos = uv - vec2(cos(aOrb), sin(aOrb)) * distOrb;
    float sD = max(sdStar4(sPos, 0.06), 0.001);
    float sparkle = 0.002 / (sD + 0.005) * sparkleGlow;
    stars += vec3(1.0, 0.85, 0.4) * sparkle;
  }

  // Floating soft bokeh bubbles
  float bokeh = smoothstep(0.12, 0.0, length(uv - vec2(sin(tLoop * 0.7) * 0.3, cos(tLoop * 0.9) * 0.3))) * 0.3;
  vec3 col = candyCol * heartMask + stars + vec3(0.4, 0.9, 1.0) * bokeh;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
