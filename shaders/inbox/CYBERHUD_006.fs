/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_006: Bio-Spectrum Telemetry HUD with 3 scenes (32-bar radial equalizer ring, Lissajous phase scope with orbital nodes, dual harmonic phase wave readout + meter frame), bio-lime/electric-turquoise palette, smooth elastic ripple drift, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uWaveAmp", "LABEL": "Signal Gain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.8 },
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

vec2 evalBioScene(vec2 p, int sceneId, float t, float bass, float amp) {
  float dL = 1e5;
  float dT = 1e5;
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  if (sceneId == 0) {
    // Scene 0: 32-bar circular radial FFT equalizer ring
    float segA = (a + PI) / (2.0 * PI) * 32.0;
    float idx = floor(segA);
    float fa = abs(fract(segA) - 0.5);
    float rnd = hash21(vec2(idx, 4.9));
    float barLen = (0.08 + 0.19 * (0.5 + 0.5 * sin(t * (3.2 + rnd * 4.0) + idx * 0.65)) * amp) + bass * 0.11;
    float rMin = 0.24;
    float rMax = rMin + barLen;
    float inAng = (fa - 0.28) * r;
    float inRad = max(rMin - r, r - rMax);
    dL = max(inAng, inRad);
    dT = abs(r - 0.20) - 0.005;
  } else if (sceneId == 1) {
    // Scene 1: Lissajous phase scope + orbital node ring
    vec2 lp = p;
    float minD = 1e5;
    for (int i = 0; i < 24; i++) {
      float fi = float(i) / 24.0 * 2.0 * PI;
      vec2 q = vec2(sin(fi * 3.0 + t * 1.4), sin(fi * 2.0 - t * 1.1)) * (0.34 + bass * 0.08) * min(amp, 1.3);
      minD = min(minD, length(lp - q) - 0.012);
    }
    dL = minD;
    float orbA = t * 1.2;
    dT = min(abs(r - 0.44) - 0.005, length(p - vec2(cos(orbA), sin(orbA)) * 0.44) - 0.025);
  } else {
    // Scene 2: Dual harmonic DNA phase wave + horizontal ticks
    float env = exp(-p.x * p.x * 1.8);
    float w1 = sin(p.x * 11.0 - t * 3.8) * (0.19 + bass * 0.09) * amp * env;
    float w2 = sin(p.x * 11.0 - t * 3.8 + PI) * (0.19 + bass * 0.09) * amp * env;
    dL = abs(p.y - w1) - 0.010;
    dT = min(abs(p.y - w2) - 0.010, max(abs(p.y) - 0.004, abs(p.x) - 0.72));
  }

  return vec2(dL, dT);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float beatPos = t * 0.72;
  float beatPhase = fract(beatPos);
  int sceneId = int(mod(floor(beatPos), 3.0));
  float switchPulse = exp(-beatPhase * 6.0);

  // Smooth elastic radial ripple
  float r = max(length(uv), 0.0005);
  float ripple = sin(r * 16.0 - t * 4.5) * 0.008 * (0.3 + uAudioHigh);
  uv *= (1.03 - uAudioBass * 0.12 - switchPulse * 0.05) + ripple;
  uv *= rot2(sin(t * 0.45) * 0.08);

  float split = 0.002 + uAudioHigh * 0.014 + switchPulse * 0.008;
  vec2 dir = normalize(uv + vec2(0.0001));

  vec2 dG = evalBioScene(uv, sceneId, t, uAudioBass, uWaveAmp);
  vec2 dR = evalBioScene(uv + dir * split, sceneId, t, uAudioBass, uWaveAmp);
  vec2 dB = evalBioScene(uv - dir * split, sceneId, t, uAudioBass, uWaveAmp);

  float lCore = (1.0 - smoothstep(0.0, px * 1.8, dG.x)) + exp(-max(dG.x, 0.0) * 24.0) * 0.52;
  float tCore = (1.0 - smoothstep(0.0, px * 1.8, dG.y)) + exp(-max(dG.y, 0.0) * 24.0) * 0.52;
  float caR = (1.0 - smoothstep(0.0, px * 1.8, min(dR.x, dR.y))) * 0.30;
  float caB = (1.0 - smoothstep(0.0, px * 1.8, min(dB.x, dB.y))) * 0.30;

  vec3 col = vec3(0.005, 0.018, 0.022);
  vec3 bioLime = vec3(0.28, 1.56, 0.62);
  vec3 turquoise = vec3(0.06, 1.12, 1.56);

  float hiSpark = 1.0 + uAudioHigh * 0.72;
  col += (bioLime * lCore + turquoise * tCore + vec3(caR * 0.5, 0.0, caB)) * hiSpark * uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
