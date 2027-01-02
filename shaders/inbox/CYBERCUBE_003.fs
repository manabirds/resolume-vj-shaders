/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_003: Fast-Sliding & Twisting 2x2x2 Cyber Cube (raymarched 44 steps) with dynamic alternating layer-turn snaps, sinusoidal domain twist, radial perspective grid backdrop, dual-tone magenta/cyan emission, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTwistAmt", "LABEL": "Twist Power", "TYPE": "float", "DEFAULT": 0.72, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Dual Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float sdRoundBox(vec3 p, vec3 b, float r) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}

// 2x2x2 fast sliding & twisting cube
vec2 mapTwistCube(vec3 p, float t, float twistAmt, float bass) {
  // Reverse diagonal tumble
  p.xz *= rot2(-t * 0.58);
  p.yz *= rot2(t * 0.36 + cos(t * 0.7) * 0.18);

  // Domain twist along Y axis scaled by uTwistAmt + uAudioBass
  float twist = (twistAmt * 0.55 * sin(t * 1.45) + bass * 0.42) * p.y;
  p.xz *= rot2(twist);

  // Quantized snappy slice rotation (alternating top/bottom layer slide)
  float cycle = t * 1.25;
  float snap = floor(cycle) + smoothstep(0.65, 1.0, fract(cycle));
  if (p.y > 0.0) {
    p.xz *= rot2(snap * (PI * 0.5));
  } else {
    p.xz *= rot2(-snap * (PI * 0.25));
  }

  // Sliding offset per half
  float slide = 0.09 * sin(t * 2.5) + bass * 0.08;
  float halfGap = 0.36 + slide;
  vec3 q = p;
  vec3 id = step(vec3(0.0), q) * 2.0 - 1.0;
  q = abs(q) - vec3(halfGap);

  float d = sdRoundBox(q, vec3(0.285), 0.045);

  // Material parity: true 3D checkerboard (0 = magenta, 1 = cyan)
  float parity = mod((id.x + id.y + id.z + 3.0) * 0.5, 2.0);
  float mat = step(0.5, parity);
  return vec2(d, mat);
}

vec3 calcNormal(vec3 p, float t, float twistAmt, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapTwistCube(p + k.xyy * h, t, twistAmt, bass).x +
    k.yyx * mapTwistCube(p + k.yyx * h, t, twistAmt, bass).x +
    k.yxy * mapTwistCube(p + k.yxy * h, t, twistAmt, bass).x +
    k.xxx * mapTwistCube(p + k.xxx * h, t, twistAmt, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Deep violet-obsidian base
  vec3 col = vec3(0.016, 0.006, 0.024);
  vec3 magenta = vec3(1.56, 0.14, 0.92);
  vec3 cyan = vec3(0.10, 1.32, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Background: vivid radial perspective grid (no gear chambers)
  float r = max(length(uv), 0.004);
  float a = atan(uv.y, uv.x);
  float gridZ = 0.85 / r - t * (1.6 + uAudioBass * 0.9);
  float gRing = abs(fract(gridZ * 0.75) - 0.5) - 0.04;
  float gSpoke = abs(fract((a + PI) / (2.0 * PI) * 24.0 + t * 0.05) - 0.5) - 0.035;
  float gridMask = max(1.0 - smoothstep(0.0, 0.05, gRing), 1.0 - smoothstep(0.0, 0.05, gSpoke));
  float bgFade = smoothstep(0.12, 0.45, r) * exp(-r * 0.55);
  vec3 gridCol = mix(magenta, cyan, 0.5 + 0.5 * sin(a * 2.0 + t * 0.5));
  col += gridCol * gridMask * bgFade * 0.42 * hiBoost;

  // Lightweight raymarching for the 2x2x2 twist cube (max 44 steps)
  float camZ = -3.35 + uAudioBass * 0.28;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.35));

  float dist = 0.0;
  float minD = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapTwistCube(p, t, uTwistAmt, uAudioBass);
    minD = min(minD, res.x);
    if (res.x < 0.0028) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.85;
    if (dist > 7.5) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uTwistAmt, uAudioBass);
    vec3 lDir = normalize(vec3(0.7, 0.75, -0.6));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));

    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 40.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.5);

    vec3 subCol = mix(magenta, cyan, matId);
    vec3 edgeCol = mix(cyan, magenta, matId);

    // Glossy dark cyber blocks with crisp dual-tone rim & specular contrast
    vec3 body = vec3(0.035, 0.018, 0.068) * (0.28 + 0.72 * diff);
    body += subCol * (0.22 * diff + 1.15 * pow(rim, 2.6)) * hiBoost;
    body += edgeCol * spec * 0.95 * hiBoost;
    col = mix(col, body, smoothstep(7.5, 2.0, dist));
  } else {
    vec3 haloCol = mix(magenta, cyan, 0.5 + 0.5 * sin(a * 2.0 - t * 1.2));
    col += haloCol * exp(-max(minD, 0.0) * 14.0) * 0.45 * hiBoost;
  }

  // Crisp subtle framing crosshair ticks
  float dEdgeTick = min(
    max(abs(abs(uv.x) - 0.74) - 0.015, abs(uv.y) - 0.003),
    max(abs(abs(uv.y) - 0.42) - 0.015, abs(uv.x) - 0.003)
  );
  col += vec3(1.4, 1.5, 1.6) * (1.0 - smoothstep(0.0, px * 2.0, dEdgeTick)) * 0.45;

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
