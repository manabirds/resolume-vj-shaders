/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic Harmonic Pendulum Orbs with Tension Threads",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
#define TWO_PI 6.28318530718

float segDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tCycle = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float audioPulse = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 1.5;

  vec2 pivot = vec2(0.0, 0.48);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 20; i++) {
    if (float(i) >= uOrbCount) break;
    float fi = float(i);
    float freqMult = 1.0 + fi * uDetune;
    float angle = sin(tCycle * freqMult) * 0.75;
    float armLength = 0.35 + fi * 0.026;

    vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * armLength;

    // Suspension thread SDF
    float dLine = segDist(uv, pivot, orbPos);
    float lineCore = smoothstep(0.0018, 0.0, dLine) * 0.3;

    // Orb Core & Glow
    float dOrb = length(uv - orbPos);
    float orbCore = smoothstep(uOrbSize * 0.6, 0.0, dOrb);
    float orbHalo = (0.0015 * (1.0 + audioPulse)) / (dOrb + 0.005);

    vec3 orbTone = mix(primaryColor.rgb, vec3(0.9, 0.2, 0.8), fi / 20.0);
    col += vec3(0.5, 0.7, 1.0) * lineCore;
    col += (vec3(1.0) * orbCore + orbTone * orbHalo) * (1.2 + audioPulse);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
