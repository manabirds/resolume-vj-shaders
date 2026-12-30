/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] A forward-gliding camera navigates cavernous KIFS Mandelbox architecture where folded metallic vaults glow along intricate geometric orbit-trap seams.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float mapMandelbox(vec3 p, out float trap) {
  vec3 offset = p;
  float dr = 1.0;
  float minR2 = 0.25;
  float maxR2 = 1.0;
  trap = 1e5;
  
  for (int i = 0; i < 6; i++) {
    p = clamp(p, -1.0, 1.0) * 2.0 - p;
    float r2 = dot(p, p);
    trap = min(trap, r2);
    if (r2 < minR2) {
      float t = maxR2 / minR2;
      p *= t;
      dr *= t;
    } else if (r2 < maxR2) {
      float t = maxR2 / r2;
      p *= t;
      dr *= t;
    }
    p = p * uScale + offset;
    dr = dr * abs(uScale) + 1.0;
  }
  return (length(p) - 1.2) / abs(dr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  vec3 ro = vec3(0.0, 0.0, -1.8 + sin(tLoop) * 0.4);
  vec3 rd = normalize(vec3(uv, 1.2));
  
  float t = 0.0;
  float trap = 0.0;
  float glowAccum = 0.0;
  
  for (int i = 0; i < 42; i++) {
    vec3 p = ro + rd * t;
    float tr = 0.0;
    float d = mapMandelbox(p, tr);
    if (d < 0.002 || t > 8.0) {
      trap = tr;
      break;
    }
    glowAccum += exp(-d * 6.0);
    t += d * 0.72;
  }
  
  vec3 col = vec3(0.01, 0.02, 0.05);
  if (t < 8.0) {
    vec3 c1 = vec3(0.05, 0.2, 0.9);
    vec3 c2 = vec3(1.0, 0.1, 0.5);
    vec3 c3 = vec3(0.1, 0.9, 0.8);
    float tNorm = clamp(trap * 1.5, 0.0, 1.0);
    vec3 surf = mix(c1, mix(c2, c3, uOrbitTint), tNorm);
    col = surf * exp(-t * 0.28);
  }
  
  col += vec3(0.1, 0.6, 1.0) * glowAccum * 0.03 * uGlow;
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
