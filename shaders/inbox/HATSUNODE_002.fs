/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HATSUNODE_002: New Year Gold Hanabi with 4 overlapping bursting chrysanthemum fireworks in blazing gold, vermilion, and pearl-white over deep midnight indigo, sparkling falling embers, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HATSUNODE", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Burst Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSparks", "LABEL": "Petal Rays", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 36.0 },
    { "NAME": "uGlowGain", "LABEL": "Hanabi Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float nS = max(floor(uSparks + 0.5), 12.0);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  vec3 vermilion = vec3(1.64, 0.20, 0.16);
  vec3 pearl = vec3(1.60, 1.56, 1.44);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.008, 0.024);

  // 4 overlapping rhythmic New Year chrysanthemum bursts
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ph = fract(t * 0.42 + fi * 0.25);
    float cycle = floor(t * 0.42 + fi * 0.25);
    vec2 center = vec2(
      (hash21(vec2(cycle, fi * 7.1)) - 0.5) * 0.78,
      (hash21(vec2(cycle, fi * 3.9)) - 0.5) * 0.36 + 0.06
    );
    vec2 p = uv - center;
    p.y += ph * ph * 0.12;
    float r = max(length(p), 0.0005);
    float a = atan(p.y, p.x);

    float rayM = pow(abs(cos(a * nS * 0.5 + fi * 0.35)), 18.0);
    float burstR = mix(0.02, 0.36 + uAudioBass * 0.06, sqrt(ph));
    float head = exp(-abs(r - burstR) * 52.0) * rayM;
    float trail = exp(-abs(r - burstR * 0.72) * 18.0) * rayM * 0.45 * smoothstep(burstR, 0.0, r);
    float fade = smoothstep(0.0, 0.08, ph) * (1.0 - smoothstep(0.55, 1.0, ph));
    vec3 fc = mod(fi, 3.0) < 1.0 ? gold : (mod(fi, 3.0) < 2.0 ? vermilion : pearl);
    col += fc * (head * 1.65 + trail) * fade * hiBoost;
    col += pearl * exp(-r * 22.0) * (1.0 - smoothstep(0.0, 0.22, ph)) * 1.15;
  }

  // Crisp subtle distant night stars
  vec2 sg = uv * 24.0;
  float sh = hash21(floor(sg));
  col += vec3(0.85, 0.90, 1.15) * smoothstep(0.10, 0.02, length(fract(sg) - 0.5)) * step(0.92, sh) * 0.5;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
