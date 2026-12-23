/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical caustics and crystal refraction visual loop with chromatic dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float causticSample(vec2 p, float t, float warp) {
  vec2 v = p;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v.x += sin(v.y * 1.6 + t + fi * 0.4) * warp / fi;
    v.y += cos(v.x * 1.4 - t * 0.8 + fi * 0.5) * warp / fi;
  }
  float d = length(fract(v) - 0.5);
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow) * 2.0 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5;
  float warpVal = uWarp * (1.0 + kick * 0.3);
  vec2 p = uv * uScale;

  float dR = causticSample(p + vec2(uDispersion, 0.0), loopT, warpVal);
  float dG = causticSample(p, loopT + 0.1, warpVal);
  float dB = causticSample(p - vec2(uDispersion, 0.0), loopT + 0.2, warpVal);

  float iR = pow(1.0 / (abs(dR) + 0.035), uGlow);
  float iG = pow(1.0 / (abs(dG) + 0.035), uGlow);
  float iB = pow(1.0 / (abs(dB) + 0.035), uGlow);

  vec3 col = vec3(iR * 0.12, iG * 0.18, iB * 0.26);
  col += vec3(0.0, 0.4, 0.6) * iG * 0.08;
  col += vec3(1.0) * pow(min(iR, min(iG, iB)), 1.3) * (0.015 + kick * 0.04);

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
