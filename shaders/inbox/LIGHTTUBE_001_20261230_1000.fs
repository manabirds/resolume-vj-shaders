/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin symmetrical colonnades of slender vertical LED light tubes flank a wide pitch-black central logo sanctuary while luminous pulses glide fluidly up and down their shafts.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float dir = sign(uDirection + 0.001);
  float kick = shapeAudio(uAudioLow);

  float xAbs = abs(uv.x);
  if (xAbs < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float sideX = (xAbs - uCenterGap) / (1.2 - uCenterGap);
  float tubeCoord = sideX * uTubeCount;
  float tubeId = floor(tubeCoord);
  float tubeGv = fract(tubeCoord) - 0.5;

  float tubeDist = abs(tubeGv);
  float tubeCore = smoothstep(0.18, 0.0, tubeDist);
  float tubeHalo = exp(-tubeDist * 16.0) * uGlow;

  float yMotion = uv.y * 3.0 + tubeId * 0.8 + loopT * 2.0 * dir;
  float pulse = smoothstep(uSegLen, 0.0, abs(fract(yMotion) - 0.5));
  pulse += kick * 0.7;

  vec3 white = vec3(0.95, 0.98, 1.0);
  vec3 ice = vec3(0.15, 0.85, 0.95);
  vec3 sapphire = vec3(0.1, 0.25, 0.9);

  vec3 col = mix(sapphire, ice, pulse);
  col = mix(col, white, tubeCore * pulse);
  col *= (tubeCore * 1.4 + tubeHalo * 0.6);

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
