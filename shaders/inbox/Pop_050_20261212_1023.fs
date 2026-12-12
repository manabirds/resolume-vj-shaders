/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.6 },
    { "NAME": "candyGloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "rimGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "heartColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.55, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.3, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0) / 4.0;
  }
  return sqrt(max(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar5(vec2 p, float r, float rf) {
  const vec2 k1 = vec2(0.809016994, -0.587785252);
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
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float bounce = sin(phase * 6.2831853) * 0.05 + audioBass * 0.06;

  vec3 col = vec3(0.0);
  vec2 hUV = uv / (heartScale * (1.0 + bounce));
  hUV.y += 0.15;
  hUV.y = -hUV.y;

  float dHeart = sdHeart(hUV * 1.6);
  if (dHeart < 0.02) {
    float inner = smoothstep(0.0, -0.3, dHeart);
    vec2 lightPos = vec2(-0.25, -0.35);
    float spec = pow(max(1.0 - length(hUV - lightPos) * 2.5, 0.0), 3.0) * candyGloss;
    float rim = smoothstep(-0.06, 0.0, dHeart) * rimGlow;
    vec3 hBase = heartColor.rgb;
    if (hueShift > 0.01) {
      hBase = mix(hBase, hBase.gbr, sin(hueShift * 6.2831853) * 0.5 + 0.5);
    }
    col = hBase * (0.6 + 0.5 * inner) + vec3(1.0) * spec + vec3(1.0, 0.6, 0.9) * rim;
  } else {
    float glow = 0.018 * rimGlow / (dHeart + 0.02);
    col += heartColor.rgb * glow;
  }

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float a = fi * 1.04719755 + tLoop;
    float rad = 0.65 + 0.12 * sin(tLoop * 2.0 + fi);
    vec2 sPos = vec2(cos(a), sin(a)) * rad;
    vec2 spUV = uv - sPos;
    float sRot = tLoop * 1.5 + fi;
    mat2 rotM = mat2(cos(sRot), -sin(sRot), sin(sRot), cos(sRot));
    float dStar = sdStar5(rotM * spUV, 0.08, 0.45);
    float sGlow = (0.003 * sparkleDensity) / (abs(dStar) + 0.006);
    col += sparkleColor.rgb * sGlow * (0.8 + 0.4 * sin(tLoop * 3.0 + fi));
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
