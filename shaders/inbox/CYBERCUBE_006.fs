/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_006: Organic Bioluminescent Metaball Cluster (raymarched 44 steps) with smooth-unioned 5-sphere pulsing ferrofluid core, thin orbiting scan rings, rising abyss bubble bokeh, emerald/violet subsurface palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Morph Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBlendAmt", "LABEL": "Melt Blend", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "uGlowGain", "LABEL": "Bio Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float smin(float a, float b, float k) {
  float h = clamp(0.5 + 0.5 * (b - a) / max(k, 0.001), 0.0, 1.0);
  return mix(b, a, h) - k * h * (1.0 - h);
}

float mapMeta(vec3 p, float t, float k, float bass) {
  float d = length(p) - (0.48 + bass * 0.10);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float a = t * (0.7 + fi * 0.18) + fi * 1.57;
    vec3 c = vec3(cos(a) * 0.56, sin(a * 1.3 + fi) * 0.44, sin(a * 0.9) * 0.48);
    float r = 0.28 + 0.08 * sin(t * 2.1 + fi * 1.8) + bass * 0.05;
    d = smin(d, length(p - c) - r, k);
  }
  // Subtle organic ripple ridge
  d += 0.015 * sin(p.y * 18.0 - t * 3.5);
  return d;
}

vec3 calcNormal(vec3 p, float t, float k, float bass) {
  const vec2 e = vec2(1.0, -1.0);
  const float h = 0.003;
  vec3 n =
    e.xyy * mapMeta(p + e.xyy * h, t, k, bass) +
    e.yyx * mapMeta(p + e.yyx * h, t, k, bass) +
    e.yxy * mapMeta(p + e.yxy * h, t, k, bass) +
    e.xxx * mapMeta(p + e.xxx * h, t, k, bass);
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.005, 0.012, 0.022);
  vec3 bioGreen = vec3(0.14, 1.48, 0.88);
  vec3 deepViolet = vec3(0.88, 0.24, 1.52);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Thin tilted scan ellipse behind/around metaball
  vec2 eu = uv * rot2(0.28);
  float dEll = abs(length(vec2(eu.x * 0.85, eu.y * 2.1)) - 0.46) - 0.003;
  col += bioGreen * (1.0 - smoothstep(0.0, px * 2.0, dEll)) * 0.35 * hiBoost;

  // Lightweight raymarch (44 steps)
  vec3 ro = vec3(0.0, 0.0, -3.2 + uAudioBass * 0.24);
  vec3 rd = normalize(vec3(uv, 1.38));
  float dist = 0.0;
  float minD = 1e5;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    float d = mapMeta(p, t, uBlendAmt, uAudioBass);
    minD = min(minD, d);
    if (d < 0.0035) {
      hit = true;
      break;
    }
    dist += d * 0.82;
    if (dist > 7.5) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uBlendAmt, uAudioBass);
    vec3 lDir = normalize(vec3(-0.5, 0.8, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 56.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.8);

    vec3 sub = mix(bioGreen, deepViolet, 0.5 + 0.5 * sin(n.y * 3.2 + t * 0.9));
    vec3 body = vec3(0.014, 0.024, 0.032) * (0.3 + 0.7 * diff);
    body += sub * (0.14 * diff + 1.35 * rim) * hiBoost;
    body += vec3(1.5, 1.65, 1.6) * spec * 1.25 * hiBoost;
    col = mix(col, body, smoothstep(7.5, 2.0, dist));
  } else {
    col += mix(bioGreen, deepViolet, 0.5) * exp(-max(minD, 0.0) * 16.0) * 0.42 * hiBoost;
  }

  // Rising abyss bubble bokeh
  for (int l = 0; l < 2; l++) {
    float lf = float(l);
    vec2 pUv = uv * (4.5 + lf * 3.0) - vec2(0.0, t * (0.35 + lf * 0.22));
    vec2 cid = floor(pUv);
    vec2 cf = fract(pUv) - 0.5;
    float rnd = hash21(cid + lf * 23.1);
    float dB = length(cf - vec2((rnd - 0.5) * 0.4, 0.0)) - (0.04 + 0.06 * rnd);
    col += bioGreen * smoothstep(0.02, -0.01, dB) * step(0.72, rnd) * 0.48 * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
