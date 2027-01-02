/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_004: Liquid Chrome Torus-Knot & Orbiting Satellite Octahedra (raymarched 44 steps) with sleek metallic Fresnel bands, cyan/indigo thin-film reflections, clean circular telemetry frame, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Orbit Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCoilFreq", "LABEL": "Knot Twist", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlowGain", "LABEL": "Chrome Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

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

float sdOcta(vec3 p, float s) {
  p = abs(p);
  return (p.x + p.y + p.z - s) * 0.57735027;
}

// Sculpted twisted torus-knot coil + 4 orbiting diamond satellites
vec2 mapKnot(vec3 p, float t, float freq, float bass) {
  vec3 kp = p;
  kp.xz *= rot2(t * 0.48);
  kp.xy *= rot2(t * 0.31);

  float r = max(length(kp.xz), 0.0005);
  float a = atan(kp.z, kp.x);
  vec2 q = vec2(r - (0.86 + bass * 0.08), kp.y);
  q *= rot2(a * floor(freq + 0.5) * 0.5 + t * 0.9);
  q.x = abs(q.x) - 0.16;
  float dKnot = length(q) - (0.14 + bass * 0.03);

  // 4 orbiting satellite octahedra
  float dSat = 1e5;
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float oa = fi * (PI * 0.5) - t * 0.85;
    vec3 sp = p - vec3(cos(oa) * 1.48, sin(oa * 2.0 + t) * 0.32, sin(oa) * 1.48);
    sp.xz *= rot2(t * 1.5 + fi);
    dSat = min(dSat, sdOcta(sp, 0.16 + bass * 0.04));
  }

  return dSat < dKnot ? vec2(dSat, 2.0) : vec2(dKnot, 1.0);
}

vec3 calcNormal(vec3 p, float t, float freq, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapKnot(p + k.xyy * h, t, freq, bass).x +
    k.yyx * mapKnot(p + k.yyx * h, t, freq, bass).x +
    k.yxy * mapKnot(p + k.yxy * h, t, freq, bass).x +
    k.xxx * mapKnot(p + k.xxx * h, t, freq, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.007, 0.009, 0.022);
  vec3 silver = vec3(1.38, 1.44, 1.55);
  vec3 indigo = vec3(0.38, 0.34, 1.52);
  vec3 cyanRim = vec3(0.14, 1.24, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Clean outer circular telemetry frame
  float r2d = max(length(uv), 0.0005);
  float a2d = atan(uv.y, uv.x);
  float dFrame = abs(r2d - 0.44) - 0.0025;
  float tickM = smoothstep(0.84, 0.98, abs(sin(a2d * 24.0 + t * 0.25)));
  col += cyanRim * (1.0 - smoothstep(0.0, px * 1.8, dFrame)) * 0.28;
  col += silver * (1.0 - smoothstep(0.0, px * 2.0, abs(r2d - 0.465) - 0.008)) * tickM * 0.35;

  // Lightweight raymarch (44 steps)
  vec3 ro = vec3(0.0, 0.0, -3.55 + uAudioBass * 0.26);
  vec3 rd = normalize(vec3(uv, 1.38));
  float dist = 0.0;
  float minD = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapKnot(p, t, uCoilFreq, uAudioBass);
    minD = min(minD, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.72;
    if (dist > 7.8) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uCoilFreq, uAudioBass);
    vec3 lDir = normalize(vec3(0.6, 0.85, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 48.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.8);

    // Liquid chrome specular banding with strong 3D contrast
    float band = smoothstep(0.15, 0.85, 0.5 + 0.5 * sin(dot(reflect(-vDir, n), vec3(2.8, 5.5, 3.2)) + t));
    vec3 chrome = mix(vec3(0.04, 0.05, 0.11), silver * 0.92, band * band) * (0.25 + 0.75 * diff);
    chrome += indigo * pow(rim, 2.2) * 0.95 * hiBoost + cyanRim * pow(rim, 3.2) * 1.35 * hiBoost;
    vec3 sat = vec3(0.05, 0.08, 0.14) + cyanRim * (0.22 * diff + 1.25 * pow(rim, 2.5)) * hiBoost;
    vec3 body = matId > 1.5 ? sat : chrome;
    body += silver * spec * 1.45 * hiBoost;
    col = mix(col, body, smoothstep(7.8, 2.2, dist));
  } else {
    col += indigo * exp(-max(minD, 0.0) * 22.0) * 0.42 * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
