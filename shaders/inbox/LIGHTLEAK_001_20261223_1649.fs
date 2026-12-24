/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cinematic anamorphic light leaks and bokeh flares",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioBoost = shapeAudio(uAudioMid) * 1.2;

  vec3 col = vec3(0.015, 0.02, 0.035);
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float pT = t + fi * 1.2566;
    vec2 node = vec2(sin(pT * 1.1) * 0.6, cos(pT * 0.9) * 0.35);
    vec2 d = uv - node;

    float bokeh = exp(-dot(d, d) * 35.0) * 0.8;
    float streakD = abs(d.y) * 45.0 + abs(d.x) * (0.8 / uStreakLength);
    float streak = exp(-streakD * 1.6) * 1.2;

    vec3 cCool = vec3(0.1, 0.65, 1.0);
    vec3 cWarm = vec3(1.0, 0.45, 0.15);
    vec3 lightCol = mix(cCool, cWarm, mod(fi * 0.35 + uWarmth, 1.0));

    col += (bokeh + streak) * lightCol * uGlow * (1.0 + audioBoost);
  }

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
