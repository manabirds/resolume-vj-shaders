/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["Gyroid", "Overlay"],
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A triply periodic gyroid minimal-surface thin shell structure twists infinitely through space, glowing with translucent rim light along its porous corridors.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.0, "MAX": 4.5},
    {"NAME": "uThickness", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.04, "MAX": 0.32},
    {"NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.65},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0}
  ]
}*/
const float PI = 3.14159265359;

float gyroidSDF(vec3 p, float scale) {
  vec3 q = p * scale;
  return abs(dot(sin(q), cos(q.zxy))) - uThickness;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);

  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;
  vec3 ro = vec3(sin(t) * 0.5, cos(t) * 0.5, TIME * uSpeed * 0.5);
  vec3 rd = normalize(vec3(uv, 1.2));

  float d = 0.0;
  float minD = 100.0;
  for (int i = 0; i < 48; i++) {
    vec3 p = ro + rd * d;
    float dist = gyroidSDF(p, uScale);
    minD = min(minD, abs(dist));
    d += abs(dist) * 0.6;
    if (d > 8.0) break;
  }

  float rim = 1.0 / (1.0 + minD * minD * 40.0 * uGlow);
  vec3 col = vec3(0.1, 0.6, 1.0) * rim * 1.8 + vec3(0.8, 0.2, 0.9) * (1.0 - smoothstep(0.0, 0.2, minD));
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col = ((1.0 - exp(-col * 1.3))) * luma;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
