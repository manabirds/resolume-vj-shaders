/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Candy Hearts & Star Sparkles",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "bounce", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.55, 1.0] },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.2, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
  }
  return sqrt(max(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                 dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar4(vec2 p, float r) {
  p = abs(p);
  float d = (p.x + p.y) - r;
  return d * 0.7071;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Centered bouncing heart
  vec2 heartUV = uv / scale;
  heartUV.y += sin(loopRad) * bounce - 0.05;
  heartUV.y = -heartUV.y; // flip right side up
  heartUV *= 2.2;

  float dH = sdHeart(heartUV);
  vec3 finalCol = vec3(0.0);

  if (dH < 0.0) {
    // 2.5D normal & candy specular
    vec2 eps = vec2(0.01, 0.0);
    vec3 norm = normalize(vec3(sdHeart(heartUV + eps.xy) - sdHeart(heartUV - eps.xy),
                               sdHeart(heartUV + eps.yx) - sdHeart(heartUV - eps.yx), 0.15));
    vec3 lightDir = normalize(vec3(-0.3 + 0.2 * cos(loopRad), 0.5 + 0.2 * sin(loopRad), 0.6));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0,0,1)), 0.0), 30.0);
    float rim = pow(1.0 - max(dot(norm, vec3(0,0,1)), 0.0), 2.5);

    vec3 candyShade = mix(heartColor.rgb, candyColor.rgb, rim * 0.5);
    finalCol = candyShade * (diff * 0.7 + 0.3) + vec3(1.0) * spec * 1.5 + rim * candyColor.rgb * 0.5;
  } else {
    // Ambient edge glow
    float glow = 0.015 / (dH * dH + 0.005) * glowIntensity;
    finalCol += heartColor.rgb * glow * 0.6;
  }

  // Orbiting star sparkles
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = loopRad + fi * 1.570796;
    vec2 starPos = vec2(cos(ang) * 0.45, sin(ang) * 0.35);
    float dStar = sdStar4(uv - starPos, 0.05 + 0.02 * sin(loopRad * 3.0 + fi));
    float starGlow = 0.004 / (abs(dStar) + 0.002) * glowIntensity;
    finalCol += candyColor.rgb * starGlow * (1.0 + beatPulse);
  }

  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.4);
  gl_FragColor = vec4(finalCol, 1.0);
}
