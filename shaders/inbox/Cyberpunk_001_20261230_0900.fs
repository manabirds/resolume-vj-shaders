/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Monolithic glowing chevron gates and twisting volumetric light ribbons rocket toward a low-angle runway camera as tumbling neon wire-cubes flank the high-energy mainstage corridor.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.33, 0.67) + shift;
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y += 0.18;
  float bass = shapeAudio(uAudioBass) * 1.5 + shapeAudio(audioBass) * 1.2;
  float loopTime = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float zTravel = mod(TIME * uSpeed * 4.0, 2.0);

  vec3 col = vec3(0.003, 0.004, 0.01);
  float pY = uv.y;

  if (pY < 0.0) {
    float depth = 0.28 / max(abs(pY), 0.001);
    vec2 roadUV = vec2(uv.x * depth, depth + zTravel * 2.0);
    float gridLines = smoothstep(0.06, 0.0, abs(fract(roadUV.x * 1.5) - 0.5));
    gridLines += smoothstep(0.08, 0.0, abs(fract(roadUV.y * 0.5) - 0.5));
    col += vec3(0.0, 0.8, 1.0) * gridLines * exp(-depth * 0.12) * 0.7;
  }

  for (int i = 1; i <= 8; i++) {
    float fi = float(i);
    float z = fi * 1.25 / max(uGateDensity, 0.5) - zTravel;
    if (z > 0.05) {
      float k = 1.0 / z;
      vec2 projUV = uv * k * 2.2;
      float chev = abs(projUV.x) + max(0.0, -projUV.y * 0.75) - 0.85;
      float thick = 0.04 * (1.0 + bass * 0.4);
      float dChev = abs(chev) - thick;
      float gateGlow = exp(-max(dChev, 0.0) * 18.0) * smoothstep(2.5, 0.1, z);
      vec3 gCol = palette(fi * 0.18 + loopTime * 0.2, uHueShift);
      col += gCol * gateGlow * (1.2 + bass * 1.0);
    }
  }

  float ribPhase = loopTime * 2.0;
  for (int r = 0; r < 2; r++) {
    float signX = (r == 0) ? -1.0 : 1.0;
    vec2 ribP = uv - vec2(signX * (0.45 + 0.1 * sin(ribPhase + uv.y * 4.0)), sin(ribPhase * 1.5 + uv.x * 2.0) * 0.1);
    float ribD = length(ribP * vec2(1.2, 4.0));
    col += vec3(1.0, 0.1, 0.6) * exp(-ribD * 12.0) * 0.9;
  }

  float centerFlare = exp(-length(uv - vec2(0.0, 0.02)) * 5.0) * (0.8 + bass * 1.5);
  col += vec3(0.2, 0.6, 1.0) * centerFlare;
  col *= uGlowIntensity;
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
