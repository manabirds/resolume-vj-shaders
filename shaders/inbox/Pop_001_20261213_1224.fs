/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glossy Pop Candy & Heart VJ Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.35, 0.65, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.3, 0.85, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  vec3 bgCol = mix(vec3(0.04, 0.02, 0.08), vec3(0.12, 0.04, 0.16), uv.y + 0.5);
  vec3 col = bgCol;

  // Plump bouncy Heart
  vec2 hUv = uv / candyScale;
  hUv.y -= sin(t * 2.0) * 0.08;
  hUv *= 1.0 - 0.12 * beatPulse;
  float dH = sdHeart(hUv * 2.5 + vec2(0.0, 0.4));
  if (dH < 0.0) {
    vec3 norm = normalize(vec3(-dH, -dH, sqrt(max(0.0, 0.25 - dH * dH))));
    vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
    float diff = max(dot(norm, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 24.0) * glossiness;
    vec3 candyBase = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(uv.y * 6.0 + t));
    col = candyBase * (0.5 + 0.6 * diff) + vec3(1.0) * spec;
    col += candyBase * pow(1.0 - abs(norm.z), 2.5) * 0.7; // rim
  }

  // Orbiting stars
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float ang = t + fi * 2.094395;
    vec2 sPos = vec2(cos(ang), sin(ang) * 0.6) * 0.45;
    vec2 sUv = uv - sPos;
    float sRot = -t * 2.0 + fi;
    mat2 rotM = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot));
    float dS = sdStar5(rotM * sUv, 0.12, 0.5);
    float starGlow = 0.015 / (abs(dS) + 0.02);
    vec3 sCol = (fi == 0.0) ? accentColor.rgb : ((fi == 1.0) ? vec3(1.0, 0.85, 0.2) : primaryColor.rgb);
    if (dS < 0.0) {
      col = mix(col, sCol + vec3(0.6), 0.95);
    } else {
      col += sCol * starGlow * 0.8;
    }
  }

  // 4-point Diamond sparkles
  vec2 spUv = fract(uv * 4.0 + vec2(sin(t), cos(t)) * 0.2) - 0.5;
  float sparkle = pow(max(0.0, 1.0 - length(spUv.x * spUv.y) * 45.0), 6.0) * sparkleDensity;
  col += vec3(1.0, 0.9, 0.8) * sparkle * (0.6 + 0.4 * sin(t * 4.0 + uv.x * 10.0));

  col = hsv2rgb(vec3(fract(hueShift + 0.0), 0.85, 1.0)) * col;
  col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
