/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Pop Candy Heart & Jewel Sparkle Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "bounceAmp", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "colorBase", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.65, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                  dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  vec2 k1 = vec2(0.80901699, -0.58778525);
  vec2 k2 = vec2(-k1.x, k1.y);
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

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * bounceAmp * (1.0 + audioBass * 0.7);

  // Background pastel gradient waves
  vec3 bg = mix(vec3(0.08, 0.02, 0.12), vec3(0.22, 0.05, 0.28), uv.y + 0.5);
  bg += 0.08 * sin(uv.x * 6.0 + tLoop);

  // Central Plump Candy Heart (2.5D Lit)
  vec2 hUv = (uv - vec2(0.0, sin(tLoop) * 0.06 + beat * 0.08)) / heartScale;
  hUv.y += 0.28; // Center offset
  hUv *= 2.2;
  float dH = sdHeart(hUv);

  vec3 col = bg;
  if (dH < 0.0) {
    float depth = sqrt(max(0.0, -dH));
    vec3 norm = normalize(vec3(dFdx(depth) * 50.0, dFdy(depth) * 50.0, 0.8));
    vec3 light = normalize(vec3(0.5, 0.8, 1.0));
    float spec = pow(max(dot(reflect(-light, norm), vec3(0,0,1)), 0.0), 16.0);
    float rim = pow(1.0 - max(norm.z, 0.0), 2.0);

    vec3 heartCol = colorBase.rgb * (0.6 + 0.4 * depth);
    col = heartCol + spec * vec3(1.0, 0.9, 0.95) * 0.9 + rim * vec3(1.0, 0.5, 0.9) * 0.8;
  }

  // Orbiting 5-point candy stars & sparkles
  for (float i = 0.0; i < 4.0; i += 1.0) {
    float a = tLoop + i * 1.570796;
    vec2 sPos = vec2(cos(a), sin(a)) * (0.55 + 0.08 * sin(tLoop * 2.0 + i));
    vec2 sUv = uv - sPos;
    float dStar = sdStar5(sUv, 0.09, 0.45);
    float sGlow = 0.003 / (abs(dStar) * abs(dStar) + 0.001);
    col += vec3(1.0, 0.85, 0.2) * sGlow * sparkleGlow * 0.35;
  }

  // Soft bokeh bubbles
  vec2 bPos = vec2(sin(uv.y * 3.0 + tLoop) * 0.3, fract(uv.y + tLoop * 0.2) - 0.5);
  float bDist = length(uv - bPos) - 0.06;
  col += vec3(0.3, 0.7, 1.0) * (0.002 / (abs(bDist) + 0.01)) * sparkleGlow * 0.3;

  col = col / (1.0 + col * 0.6);
  gl_FragColor = vec4(col, 1.0);
}
