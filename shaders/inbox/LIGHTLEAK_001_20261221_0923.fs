/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Cinematic anamorphic light leaks and optical bokeh flares [Layer4 / Main Visual Loop]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 1.6;

  vec3 coolColor = vec3(0.08, 0.52, 1.0);
  vec3 warmColor = vec3(1.0, 0.42, 0.08);
  vec3 baseTone = mix(coolColor, warmColor, uWarmth);

  vec3 acc = vec3(0.015, 0.02, 0.035);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float p1 = tLoop + fi * 1.0471975;
    float p2 = tLoop * 1.5 + fi * 0.785398;
    vec2 node = vec2(sin(p1) * 0.75, cos(p2) * 0.42);
    vec2 d = uv - node;

    float streakY = d.y * (14.0 / max(uStreakLength, 0.1));
    float streakX = d.x * 1.1;
    float streakDist = sqrt(streakX * streakX + streakY * streakY);
    float streak = (0.012 / (streakDist + 0.014)) * uGlow;

    float rD = length(d);
    float bokeh = smoothstep(0.4, 0.08, rD) * exp(-rD * 2.8) * 0.55 * uGlow;

    vec3 streakRGB = vec3(
      (0.012 / (sqrt(streakX * streakX + (streakY - 0.02) * (streakY - 0.02)) + 0.015)),
      streak,
      (0.012 / (sqrt(streakX * streakX + (streakY + 0.02) * (streakY + 0.02)) + 0.015))
    );

    vec3 nodeTint = mix(baseTone, vec3(0.9, 0.2, 0.8), sin(fi + tLoop) * 0.5 + 0.5);
    acc += (streakRGB * 0.8 + bokeh) * nodeTint * (1.0 + audioBoost);
  }

  acc = rgbHue(acc, hueShift);
  acc = acc / (acc + vec3(1.0));
  gl_FragColor = vec4(acc, 1.0);
}
