/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Towering vaulted monoliths carved by recursive box-and-sphere folds sweep overhead during a low helicoidal ascent, illuminating glowing orbit-trap seams along sharp chamfered metallic ribs.",
  "TYPE": "generator",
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

float gTrap = 0.0;

float map(vec3 p, float scaleMod) {
  vec3 offset = p;
  float dr = 1.0;
  float trap = 1e5;
  for (int i = 0; i < 5; i++) {
    p = clamp(p, -1.0, 1.0) * 2.0 - p;
    float r2 = dot(p, p);
    trap = min(trap, abs(p.y * p.x) + 0.2 * r2);
    if (r2 < 0.25) {
      float t1 = 4.0;
      p *= t1;
      dr *= t1;
    } else if (r2 < 1.0) {
      float t2 = 1.0 / r2;
      p *= t2;
      dr *= t2;
    }
    p = p * scaleMod + offset;
    dr = dr * abs(scaleMod) + 1.0;
  }
  gTrap = trap;
  return (length(p) - 1.2) / abs(dr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioMod = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5) * 0.15;
  float foldScale = uScale + 0.08 * sin(t) + audioMod;
  
  // Helicoidal camera ascent beneath brutalist ribs
  vec3 ro = vec3(2.8 * cos(t * 0.5), 1.2 + 0.3 * sin(t), 2.8 * sin(t * 0.5));
  vec3 ta = vec3(0.0, 0.5 + 0.2 * cos(t), 0.0);
  vec3 ww = normalize(ta - ro);
  vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
  vec3 vv = cross(uu, ww);
  vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.35 * ww);
  
  float totalDist = 0.0;
  float minStep = 0.001;
  float glowAccum = 0.0;
  float trapSample = 0.0;
  
  for (int i = 0; i < 42; i++) {
    vec3 pos = ro + rd * totalDist;
    float d = map(pos, foldScale);
    glowAccum += exp(-d * 6.0);
    if (d < minStep || totalDist > 14.0) {
      trapSample = gTrap;
      break;
    }
    totalDist += d * 0.72;
  }
  
  vec3 col = vec3(0.01, 0.01, 0.02);
  if (totalDist < 14.0) {
    vec3 p = ro + rd * totalDist;
    vec2 eps = vec2(0.005, 0.0);
    vec3 nor = normalize(vec3(
      map(p + eps.xyy, foldScale) - map(p - eps.xyy, foldScale),
      map(p + eps.yxy, foldScale) - map(p - eps.yxy, foldScale),
      map(p + eps.yyx, foldScale) - map(p - eps.yyx, foldScale)
    ));
    
    vec3 lightDir = normalize(vec3(0.6, 0.8, -0.5));
    float diff = max(dot(nor, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, nor), -rd), 0.0), 24.0);
    float rim = pow(1.0 - max(dot(-rd, nor), 0.0), 3.0);
    
    vec3 indigo = vec3(0.05, 0.1, 0.35);
    vec3 cyan = vec3(0.0, 0.85, 1.0);
    vec3 magenta = vec3(1.0, 0.15, 0.55);
    vec3 trapCol = mix(indigo, mix(cyan, magenta, uOrbitTint), clamp(trapSample * 1.5, 0.0, 1.0));
    
    col = trapCol * (diff * 0.8 + 0.2) + cyan * rim * 1.4 + vec3(1.0) * spec * 0.6;
    col += magenta * glowAccum * 0.03 * uGlow;
  } else {
    col += vec3(0.02, 0.06, 0.15) * glowAccum * 0.04 * uGlow;
  }
  
  gl_FragColor = vec4(acesApprox(col), 1.0);
}
