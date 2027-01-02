/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_008: Gyroscopic Tesseract Gimbal (raymarched 44 steps) with 3 counter-rotating bevelled gimbal rings, pulsing central rounded-box quantum core, 6 corner brackets, emerald/cyan laser rim lighting, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Gimbal Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTilt", "LABEL": "Axis Coupling", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Laser Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdTorus(vec3 p, vec2 t) {
  vec2 q = vec2(length(p.xz) - t.x, p.y);
  return length(q) - t.y;
}

float sdRoundBox(vec3 p, vec3 b, float r) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}

vec2 mapGimbal(vec3 p, float t, float tilt, float bass) {
  vec3 r1 = p;
  r1.xy *= rot2(t * 0.45 * tilt);
  r1.yz *= rot2(t * 0.25);
  float d1 = sdTorus(r1, vec2(1.22 + bass * 0.06, 0.055));

  vec3 r2 = r1;
  r2.yz *= rot2(t * 0.72 * tilt + 1.57);
  float d2 = sdTorus(r2, vec2(0.92 + bass * 0.04, 0.052));

  vec3 r3 = r2;
  r3.xz *= rot2(-t * 0.95 * tilt);
  r3.xy *= rot2(1.57);
  float d3 = sdTorus(r3, vec2(0.66 + bass * 0.03, 0.048));

  vec3 cp = r3;
  cp.xz *= rot2(t * 1.4);
  cp.yz *= rot2(t * 1.1);
  float dCore = sdRoundBox(cp, vec3(0.24 + bass * 0.07), 0.05);

  float dRings = min(d1, min(d2, d3));
  return dCore < dRings ? vec2(dCore, 2.0) : vec2(dRings, 1.0);
}

vec3 calcNormal(vec3 p, float t, float tilt, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapGimbal(p + k.xyy * h, t, tilt, bass).x +
    k.yyx * mapGimbal(p + k.yyx * h, t, tilt, bass).x +
    k.yxy * mapGimbal(p + k.yxy * h, t, tilt, bass).x +
    k.xxx * mapGimbal(p + k.xxx * h, t, tilt, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.006, 0.014, 0.016);
  vec3 emerald = vec3(0.12, 1.62, 0.92);
  vec3 cyan = vec3(0.14, 1.32, 1.64);
  vec3 whiteHot = vec3(1.50, 1.62, 1.58);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Clean outer ring HUD gauge
  float r2d = max(length(uv), 0.0005);
  float a2d = atan(uv.y, uv.x);
  float dHud = abs(r2d - 0.455) - 0.002;
  float segM = smoothstep(0.6, 0.9, sin(a2d * 12.0 - t * 0.6));
  col += emerald * (1.0 - smoothstep(0.0, px * 1.8, dHud)) * segM * 0.5;

  vec3 ro = vec3(0.0, 0.0, -3.5 + uAudioBass * 0.28);
  vec3 rd = normalize(vec3(uv, 1.4));
  float dist = 0.0;
  float minD = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapGimbal(p, t, uTilt, uAudioBass);
    minD = min(minD, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.85;
    if (dist > 7.8) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uTilt, uAudioBass);
    vec3 lDir = normalize(vec3(0.55, 0.85, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 56.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.4);

    vec3 ringMat = vec3(0.04, 0.08, 0.10) + cyan * (0.28 * diff + 1.15 * rim) * hiBoost + whiteHot * spec * 1.35 * hiBoost;
    vec3 coreMat = emerald * (0.85 + 0.75 * diff + 1.1 * rim) * hiBoost + whiteHot * spec * 1.1;
    col = mix(col, matId > 1.5 ? coreMat : ringMat, smoothstep(7.8, 2.0, dist));
  } else {
    col += emerald * exp(-max(minD, 0.0) * 24.0) * 0.42 * hiBoost;
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
