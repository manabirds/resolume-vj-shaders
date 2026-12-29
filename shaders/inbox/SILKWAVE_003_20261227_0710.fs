/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Horizontal bundle of razor-thin platinum-white, ice-cyan, and sapphire silk filament threads with multi-octave trigonometric domain warping and gradient-normalized iso-contours.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.02, "MAX": 0.45 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.05, "MAX": 1.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

vec2 trigDomainWarp(vec2 p, float t, float twist) {
  float w1 = sin(p.x * 2.4 + t) * cos(p.y * 3.1 - t * 0.5);
  float w2 = sin(p.x * 4.8 - t * 1.3 + w1 * twist) * 0.45;
  float w3 = cos(p.x * 7.5 + p.y * 2.0 + t * 0.7) * 0.2;
  return vec2(p.x + 0.05 * w2, p.y + (w1 * 0.045 + w2 * 0.03 + w3 * 0.015) * (0.4 + 0.6 * twist));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / uScale;

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  vec2 wp = trigDomainWarp(p, tLoop, uTwist + midEnv * 0.8);

  const int NUM_THREADS = 16;
  vec3 col = vec3(0.0);
  float ampMod = uWaveAmp * (1.0 + 0.65 * midEnv + 0.4 * lowEnv);
  float breath = 0.82 + 0.18 * sin(tLoop * 2.0);

  for (int i = 0; i < NUM_THREADS; i++) {
    float fi = float(i) / float(NUM_THREADS - 1);
    float centered = fi - 0.5;
    float phase = fi * uPhaseSpread * TAU + tLoop;

    float env = exp(-pow(wp.x * 1.15, 2.0)) * breath;
    float yHarmonic = sin(wp.x * 3.8 + phase) * 0.68
                    + sin(wp.x * 7.2 - phase * 0.7 + uTwist * wp.x) * 0.32;
    float targetY = centered * 0.24 * (1.0 + 0.35 * lowEnv) + yHarmonic * ampMod * env;

    float field = wp.y - targetY;
    float gradNorm = max(fwidth(field), 0.0018);
    float isoDist = abs(field) / gradNorm;

    float core = smoothstep(1.85, 0.0, isoDist);
    float halo = 0.22 * exp(-abs(field) * 48.0);
    float shimmer = 0.75 + 0.25 * cos(wp.x * 10.0 - tLoop * 3.0 + fi * 4.0);

    vec3 threadCol = mix(vec3(0.08, 0.42, 0.96), vec3(0.24, 0.90, 1.0), 0.5 + 0.5 * sin(fi * 5.0 + tLoop));
    threadCol = mix(threadCol, vec3(0.95, 0.98, 1.0), core * (0.7 + 0.3 * highEnv));

    col += threadCol * (core * shimmer + halo * (0.5 + 0.7 * highEnv));
  }

  float edge = 0.88;
  float horizFade = smoothstep(edge, edge - 0.15, abs(uv.x));
  float vertNegSpace = smoothstep(0.46, 0.18, abs(uv.y));
  col *= horizFade * vertNegSpace * (0.42 + 0.58 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
