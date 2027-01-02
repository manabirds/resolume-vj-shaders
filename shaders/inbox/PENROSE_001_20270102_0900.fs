/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Carved obsidian-glass Penrose rhombi lock into an infinite fivefold aperiodic mosaic laced with luminous golden-ratio cyan and champagne-gold beveled ridges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float penroseWaves(vec2 p, float t, out float ridgeMin) {
  float s = 0.0;
  ridgeMin = 10.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
    float w = cos(dot(p, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6 * (mod(float(i), 2.0) * 2.0 - 1.0));
    s += w;
    ridgeMin = min(ridgeMin, abs(w));
  }
  return s;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float dynScale = uScale * (1.0 + bass * 0.08);
  vec2 p = uv * dynScale;

  float ridgeMin = 0.0;
  float field = penroseWaves(p, loopT, ridgeMin);
  float seam = abs(dFdx(field)) + abs(dFdy(field));
  float seamSharp = smoothstep(0.08, 0.45, seam * 0.8);
  float ridgeGlow = exp(-ridgeMin * 9.0) * uGlow;

  vec3 obsidian = vec3(0.02, 0.027, 0.07);
  vec3 cyan = vec3(0.024, 0.714, 0.831);
  vec3 indigo = vec3(0.31, 0.275, 0.898);
  vec3 gold = vec3(0.961, 0.769, 0.412);

  float tileHatch = sin(field * 3.14159265) * 0.5 + 0.5;
  vec3 tileCol = mix(obsidian, indigo * 0.35, tileHatch);
  vec3 seamCol = mix(cyan, gold, uGoldMix * (0.5 + 0.5 * sin(field * 2.0 + loopT)));
  vec3 col = tileCol + seamCol * (seamSharp * 1.6 + ridgeGlow * (1.0 + bass * 1.2));

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
