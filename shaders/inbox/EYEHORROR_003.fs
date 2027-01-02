/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "EYEHORROR_003: Biblically-Accurate Seraphim Ring of Eyes with 3 nested rotating tilted rings lined with glowing golden and crimson eyes over stark void blackness, razor strobe halos, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["EYEHORROR", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Orbit Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uEyeCount", "LABEL": "Eyes Per Ring", "TYPE": "float", "DEFAULT": 10.0, "MIN": 6.0, "MAX": 14.0 },
    { "NAME": "uGlowGain", "LABEL": "Seraph Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  vec3 col = vec3(0.008, 0.004, 0.008);
  vec3 gold = vec3(1.58, 1.18, 0.28);
  vec3 crimson = vec3(1.58, 0.14, 0.18);
  vec3 whiteHot = vec3(1.58, 1.52, 1.36);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  float nEyes = floor(uEyeCount + 0.5);
  // 3 nested rotating tilted seraphim eye rings
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float rad = 0.22 + fi * 0.115 + uAudioBass * 0.025;
    vec2 rp = p * rot2(t * (0.35 + fi * 0.18) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));
    float rr = max(length(rp), 0.0005);
    float ra = atan(rp.y, rp.x);

    float dRing = abs(rr - rad) - 0.005;
    col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dRing)) * 1.1 + exp(-max(dRing, 0.0) * 30.0) * 0.45) * hiBoost;

    // Eyes dotted cleanly around ring circumference
    float seg = 2.0 * PI / nEyes;
    float eIdx = floor((ra + PI) / seg);
    float eAng = (eIdx + 0.5) * seg - PI;
    vec2 ePos = vec2(cos(eAng), sin(eAng)) * rad;
    vec2 ep = (rp - ePos) * rot2(eAng + PI * 0.5);
    float blink = 0.68 + 0.32 * sin(t * 3.0 + eIdx * 1.7 + fi * 2.1);
    float dEye = length(vec2(ep.x * 0.85, ep.y * 1.85 / max(blink, 0.25))) - 0.025;
    float dIris = length(ep) - 0.011;
    float dPupil = length(vec2(ep.x * 2.6, ep.y * 0.9)) - 0.008;
    float mEye = 1.0 - smoothstep(0.0, px * 1.8, dEye);
    float mIris = 1.0 - smoothstep(0.0, px * 1.6, dIris);
    float mPupil = 1.0 - smoothstep(0.0, px * 1.4, dPupil);
    vec3 eyeCol = mix(whiteHot * 0.95, crimson * 1.35, mIris);
    eyeCol = mix(eyeCol, vec3(0.01, 0.0, 0.01), mPupil);
    col = mix(col, eyeCol * hiBoost, mEye);
  }

  // Blazing central halo eye
  float rC = length(p);
  col += whiteHot * exp(-rC * 12.0) * (1.1 + uAudioBass * 0.5);
  col *= 1.0 - smoothstep(0.045, 0.025, abs(p.x) * 2.4 + abs(p.y) * 0.7) * 0.92;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
