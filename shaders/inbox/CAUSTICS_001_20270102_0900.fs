/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Iterative trigonometric domain warping weaves shimmering webs of refractive optical caustics across the entire frame with crisp RGB spatial dispersion along every luminous ridge.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float causticOctave(vec2 p, float t) {
  vec2 v = p;
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    v += vec2(
      sin(v.y * 1.5 + t * 0.4 + fi) + cos(v.x * 0.8 + t * 0.3),
      cos(v.x * 1.4 - t * 0.5 + fi) + sin(v.y * 0.9 - t * 0.2)
    ) * 0.5;
  }
  return length(sin(v) * cos(v.yx));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  float warpAmt = uWarp * (1.0 + kick * 0.35);
  
  // Domain warp RGB channels separately for chromatic dispersion
  float dR = causticOctave(p * (1.0 + uDispersion) + vec2(t * 0.1, 0.0) * warpAmt, t);
  float dG = causticOctave(p + vec2(0.0, t * 0.1) * warpAmt, t);
  float dB = causticOctave(p * (1.0 - uDispersion) - vec2(t * 0.08, t * 0.05) * warpAmt, t);
  
  // Reciprocal caustic ridge glow
  float rVal = pow(1.0 / (abs(dR) + 0.04), uGlow);
  float gVal = pow(1.0 / (abs(dG) + 0.04), uGlow);
  float bVal = pow(1.0 / (abs(dB) + 0.04), uGlow);
  
  vec3 col = vec3(rVal * 0.28, gVal * 0.65, bVal * 1.1) * 0.06;
  col += vec3(0.1, 0.8, 0.9) * gVal * 0.02;
  col *= (1.0 + kick * 2.0);
  
  // Liquid ambient depth
  col += vec3(0.01, 0.04, 0.08);
  
  // Soft ACES filmic tonemap
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
