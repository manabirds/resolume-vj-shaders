/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cinematic Anamorphic Light Leaks & Bokeh Flares",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midBoost = pow(clamp(uAudioMid > 0.0 ? uAudioMid : audioMed, 0.0, 1.0), 2.5);

  vec3 coolTone = vec3(0.05, 0.45, 0.95);
  vec3 warmTone = vec3(1.0, 0.42, 0.12);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float pOffset = fi * 1.04719755;
    vec2 lightPos = vec2(
      sin(t * 1.0 + pOffset * 1.7) * 0.75,
      cos(t * 1.5 + pOffset * 2.3) * 0.45
    );
    vec2 delta = uv - lightPos;

    float streakDist = length(vec2(delta.x / (3.5 * uStreakLength), delta.y * 3.5));
    float streak = 0.015 / (streakDist + 0.015);

    float bokehDist = length(delta);
    float bokeh = smoothstep(0.45, 0.05, bokehDist) * 0.45;
    bokeh += 0.02 / (bokehDist + 0.03);

    float nodeMix = clamp(0.5 + 0.5 * sin(t + fi * 2.1), 0.0, 1.0);
    vec3 lightCol = mix(coolTone, warmTone, clamp(uWarmth + 0.3 * (nodeMix - 0.5), 0.0, 1.0));
    col += (streak * 1.6 + bokeh) * lightCol;
  }

  col *= uGlow * (1.0 + 1.8 * midBoost);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
