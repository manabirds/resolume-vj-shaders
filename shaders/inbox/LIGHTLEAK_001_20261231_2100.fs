/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Cinematic light streaks and soft chromatic bokeh disks sweep horizontally across a warm atmospheric wash.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float audioMod = shapeAudio(uAudioMid);

  vec3 col = vec3(0.05, 0.02, 0.08);

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float nx = sin(t * 0.5 + fi * 1.7) * 0.5;
    float ny = cos(t * 0.3 + fi * 2.1) * 0.3;
    vec2 center = vec2(nx, ny);

    vec2 p = uv - center;
    p.x *= uStreakLength;

    float d = length(p);
    float streak = exp(-d * 4.0) * (1.5 + audioMod);
    float bokeh = smoothstep(0.4, 0.0, d);

    vec3 flareCol = mix(
      vec3(0.1, 0.6, 1.0),
      vec3(1.0, 0.6 + uWarmth * 0.4, 0.2),
      sin(fi + t * 0.2) * 0.5 + 0.5
    );

    col += flareCol * (streak * 0.8 + bokeh * 0.4) * uGlow;
  }

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
