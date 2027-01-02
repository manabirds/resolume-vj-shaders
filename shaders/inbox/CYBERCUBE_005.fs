/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_005: Floating Split Monolith Pyramid & Crown Halo (raymarched 44 steps) with glowing horizontal energy slice gaps, rotating triangular floating ring, wireframe horizon grid floor, solar gold/obsidian/white-hot palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSliceGap", "LABEL": "Energy Slice", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uGlowGain", "LABEL": "Solar Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdTorus(vec3 p, vec2 t) {
  vec2 q = vec2(length(p.xz) - t.x, p.y);
  return length(q) - t.y;
}

// Split levitating pyramid monolith + glowing crown ring
vec2 mapMonolith(vec3 p, float t, float gapAmt, float bass) {
  vec3 mp = p;
  mp.y += sin(t * 1.1) * 0.06;
  mp.xz *= rot2(t * 0.42);

  // Tapered pyramid approximation using clipped octahedron
  vec3 ap = abs(mp);
  float h = 1.15;
  float taper = clamp((h - mp.y) * 0.62, 0.0, 1.0);
  float dPyr = max(max(ap.x, ap.z) - taper, abs(mp.y) - h * 0.72);

  // Horizontal glowing energy slice cuts
  float sliceWave = abs(fract(mp.y * 2.2 - t * 0.35) - 0.5);
  float cutW = 0.035 + 0.045 * gapAmt + bass * 0.03;
  float matSlice = sliceWave < cutW ? 2.0 : 1.0;
  float dCut = max(dPyr, cutW * 0.55 - sliceWave);
  float dBody = max(dPyr, -(cutW * 0.35 - sliceWave));

  // Floating gold crown halo ring near apex
  vec3 rp = p - vec3(0.0, 0.62 + bass * 0.08, 0.0);
  rp.xz *= rot2(-t * 0.9);
  rp.xy *= rot2(sin(t * 0.7) * 0.25);
  float dHalo = sdTorus(rp, vec2(0.72, 0.024));

  vec2 res = vec2(min(dBody, dCut), matSlice);
  if (dHalo < res.x) res = vec2(dHalo, 3.0);
  return res;
}

vec3 calcNormal(vec3 p, float t, float gapAmt, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapMonolith(p + k.xyy * h, t, gapAmt, bass).x +
    k.yyx * mapMonolith(p + k.yyx * h, t, gapAmt, bass).x +
    k.yxy * mapMonolith(p + k.yxy * h, t, gapAmt, bass).x +
    k.xxx * mapMonolith(p + k.xxx * h, t, gapAmt, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.016, 0.010, 0.006);
  vec3 solarGold = vec3(1.58, 1.12, 0.22);
  vec3 whiteHot = vec3(1.62, 1.54, 1.38);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Horizon perspective wireframe floor grid (y < -0.08) with resolution-independent AA
  if (uv.y < -0.08) {
    float depth = 0.25 / max(-uv.y - 0.06, 0.005);
    vec2 floorUv = vec2(uv.x * depth, depth + t * (1.8 + uAudioBass * 0.9));
    vec2 g = abs(fract(floorUv * 1.4) - 0.5);
    float aa = max(px * depth * 1.8, 0.018);
    float grid = smoothstep(aa + 0.03, 0.005, min(g.x, g.y));
    col += solarGold * grid * exp(-depth * 0.14) * 0.45 * hiBoost;
  } else {
    // Solar halo behind apex
    col += solarGold * exp(-length(uv - vec2(0.0, 0.08)) * 3.8) * (0.28 + uAudioBass * 0.24);
  }

  // Lightweight raymarch (44 steps)
  vec3 ro = vec3(0.0, 0.12, -3.55 + uAudioBass * 0.28);
  vec3 rd = normalize(vec3(uv, 1.4));
  float dist = 0.0;
  float minD = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapMonolith(p, t, uSliceGap, uAudioBass);
    minD = min(minD, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.85;
    if (dist > 8.0) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uSliceGap, uAudioBass);
    vec3 lDir = normalize(vec3(0.55, 0.85, -0.7));
    vec3 vDir = -rd;
    float diff = max(dot(n, lDir), 0.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);

    vec3 body = matId > 2.5
      ? (vec3(0.12, 0.07, 0.02) + solarGold * (0.35 * diff + 1.2 * rim) * hiBoost)
      : (matId > 1.5
          ? whiteHot * (1.25 + 0.45 * rim) * hiBoost
          : vec3(0.04, 0.028, 0.018) * (0.25 + 0.75 * diff) + solarGold * rim * 1.35 * hiBoost);
    col = mix(col, body, smoothstep(8.0, 2.2, dist));
  } else {
    col += solarGold * exp(-max(minD, 0.0) * 24.0) * 0.45 * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
