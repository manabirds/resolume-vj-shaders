/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_007: Hollow Menger Sponge Vault (raymarched 44 steps, 3 recursive cross-cut iterations) with brushed obsidian armor, fiery crimson/amber internal core glow, crisp bevel specular highlights, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Rotate Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCoreGlow", "LABEL": "Core Heat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Vault Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float sdCross(vec3 p) {
  vec3 a = abs(p);
  float da = max(a.x, a.y);
  float db = max(a.y, a.z);
  float dc = max(a.z, a.x);
  return min(da, min(db, dc)) - 1.0;
}

vec2 mapMenger(vec3 p, float t, float bass) {
  p.xz *= rot2(t * 0.42);
  p.xy *= rot2(t * 0.27);
  float dCore = length(p) - (0.36 + bass * 0.09);

  float d = sdBox(p, vec3(0.96 + bass * 0.06));
  float s = 1.0;
  for (int i = 0; i < 3; i++) {
    vec3 a = mod(p * s, 2.0) - 1.0;
    s *= 3.0;
    vec3 r = 1.0 - 3.0 * abs(a);
    float c = sdCross(r) / s;
    d = max(d, c);
  }
  return dCore < d ? vec2(dCore, 2.0) : vec2(d, 1.0);
}

vec3 calcNormal(vec3 p, float t, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapMenger(p + k.xyy * h, t, bass).x +
    k.yyx * mapMenger(p + k.yyx * h, t, bass).x +
    k.yxy * mapMenger(p + k.yxy * h, t, bass).x +
    k.xxx * mapMenger(p + k.xxx * h, t, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.012, 0.006, 0.012);
  vec3 crimson = vec3(1.62, 0.16, 0.18);
  vec3 amber = vec3(1.62, 0.88, 0.16);
  vec3 steel = vec3(1.18, 1.24, 1.38);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  // Crisp subtle corner reticle lines
  float dCross = min(abs(uv.x), abs(uv.y)) - 0.0018;
  float mRad = smoothstep(0.46, 0.48, length(uv));
  col += amber * (1.0 - smoothstep(0.0, px * 1.8, dCross)) * mRad * 0.45;

  vec3 ro = vec3(0.0, 0.0, -3.35 + uAudioBass * 0.25);
  vec3 rd = normalize(vec3(uv, 1.42));
  float dist = 0.0;
  float minCore = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapMenger(p, t, uAudioBass);
    if (res.y > 1.5) minCore = min(minCore, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.88;
    if (dist > 7.5) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uAudioBass);
    vec3 lDir = normalize(vec3(0.6, 0.8, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 42.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.5);
    float coreAtt = exp(-max(length(p) - 0.36, 0.0) * 3.8) * uCoreGlow;

    vec3 vault = vec3(0.05, 0.04, 0.06) + steel * (0.28 * diff + 0.85 * spec) * hiBoost;
    vault += crimson * (coreAtt * 1.15 + rim * 0.65) * hiBoost;
    vec3 coreCol = mix(crimson, amber, 0.5 + 0.5 * sin(t * 4.0)) * 1.45 * uCoreGlow;
    col = mix(col, matId > 1.5 ? coreCol : vault, smoothstep(7.5, 2.0, dist));
  }
  col += amber * exp(-max(minCore, 0.0) * 14.0) * 0.35 * uCoreGlow * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
