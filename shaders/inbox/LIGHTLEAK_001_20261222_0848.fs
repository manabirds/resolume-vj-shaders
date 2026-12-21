/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Cinematic Anamorphic Light Leaks & Bokeh Flares",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 1.5;

  vec3 coolTone = vec3(0.08, 0.45, 0.95);
  vec3 warmTone = vec3(1.0, 0.55, 0.15);
  vec3 baseTone = mix(coolTone, warmTone, uWarmth);

  vec3 col = vec3(0.008, 0.005, 0.012);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float pOffset = fi * 1.047197;
    vec2 nodePos = vec2(
      sin(t * 1.0 + pOffset) * 0.75 + cos(t * 0.5 + fi) * 0.2,
      cos(t * 1.5 + pOffset) * 0.45 + sin(t * 0.7 - fi) * 0.15
    );

    vec2 d = uv - nodePos;
    float distR = length(d);

    // Anamorphic horizontal streak with chromatic offset
    float streakR = exp(-abs(d.y) * (45.0 / uStreakLength) - abs(d.x - 0.01) * 1.2);
    float streakG = exp(-abs(d.y) * (48.0 / uStreakLength) - abs(d.x) * 1.2);
    float streakB = exp(-abs(d.y) * (52.0 / uStreakLength) - abs(d.x + 0.01) * 1.2);
    vec3 streak = vec3(streakR, streakG, streakB) * (1.2 + audioBoost);

    // Soft bokeh discs
    float bokeh = smoothstep(0.35, 0.02, distR) * 0.35 + (0.012 / (distR * distR + 0.015));
    vec3 nodeColor = mix(baseTone, vec3(0.9, 0.2, 0.7), 0.5 + 0.5 * sin(fi * 2.1 + t + hueShift * TWO_PI));

    col += (streak * 1.8 + bokeh * nodeColor) * (uGlow * 0.35);
  }

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
