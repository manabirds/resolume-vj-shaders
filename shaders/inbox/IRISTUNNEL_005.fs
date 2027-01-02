/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_005: Emerald Sonar Radar Turbine Tunnel with 36 radial fins illuminated by a rotating sweeping radar highlight wedge, 5-blade pentagonal iris shutter, emerald-lime twin aperture rings, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sonar Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Pent Iris Depth", "TYPE": "float", "DEFAULT": 0.80, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Sonar Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdPentagon(vec2 p, float r) {
  const vec3 k = vec3(0.809016994, 0.587785252, 0.726542528);
  p.x = abs(p.x);
  p -= 2.0 * min(dot(vec2(-k.x, k.y), p), 0.0) * vec2(-k.x, k.y);
  p -= 2.0 * min(dot(vec2(k.x, k.y), p), 0.0) * vec2(k.x, k.y);
  p -= vec2(clamp(p.x, -r * k.z, r * k.z), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.11);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.004, 0.018, 0.012);
  vec3 emerald = vec3(0.10, 1.38, 0.68);
  vec3 limeHot = vec3(0.85, 1.62, 0.92);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Sweeping sonar radar highlight wedge
  float sweepDiff = mod(a - t * 2.1, 2.0 * PI);
  float radarBoost = 0.25 + 1.15 * exp(-sweepDiff * 1.9);

  // 36 radial LED fins modulated by rotating sonar sweep
  float finCount = 36.0;
  float aFin = (a + PI) / (2.0 * PI) * finCount;
  float finF = abs(fract(aFin) - 0.5);
  float finBar = smoothstep(0.19, 0.04, finF);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.44 + fi * 0.25);
    float rad = mix(0.15, 1.28, z * z);
    float band = smoothstep(0.15 * z, 0.0, abs(r - rad));
    float fade = smoothstep(0.0, 0.16, z) * (1.0 - smoothstep(0.78, 1.0, z));
    col += mix(emerald, limeHot, smoothstep(0.6, 1.2, radarBoost)) * finBar * band * fade * radarBoost * 0.78 * hiBoost;
  }

  // 5-blade pentagonal iris shutter
  float irisCycle = fract(t * 0.46);
  float irisSize = mix(0.19, 0.98, irisCycle * irisCycle) * (1.0 - uAudioBass * 0.05);
  float irisBand = 0.08 * mix(0.45, 1.5, irisCycle);
  vec2 pp = p * rot2(-t * 0.22);
  float dPenDist = abs(sdPentagon(pp, irisSize));
  float inIris = smoothstep(irisBand, irisBand * 0.62, dPenDist);
  float irisFade = smoothstep(0.04, 0.22, irisCycle) * (1.0 - smoothstep(0.78, 1.0, irisCycle));

  col = mix(col, vec3(0.006, 0.022, 0.016), inIris * irisFade * 0.85 * min(uIrisAmt, 1.1));
  float dSlit = abs(dPenDist - irisBand * 0.84);
  col += limeHot * ((1.0 - smoothstep(0.0, px * 1.8, dSlit)) + exp(-max(dSlit, 0.0) * 32.0) * 0.44) * irisFade * uIrisAmt * 0.68 * hiBoost;

  // Twin emerald-lime aperture core rings
  float dC1 = abs(r - (0.195 + uAudioBass * 0.025)) - 0.004;
  float dC2 = abs(r - (0.245 + uAudioBass * 0.032)) - 0.0028;
  col += limeHot * ((1.0 - smoothstep(0.0, px * 1.8, dC1)) + exp(-max(dC1, 0.0) * 32.0) * 0.48) * 0.88 * hiBoost;
  col += emerald * ((1.0 - smoothstep(0.0, px * 1.8, dC2)) + exp(-max(dC2, 0.0) * 32.0) * 0.42) * 0.65 * hiBoost;

  col *= smoothstep(0.04, 0.105, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
