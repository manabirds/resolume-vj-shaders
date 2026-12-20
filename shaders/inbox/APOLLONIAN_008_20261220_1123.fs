/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float s = 1.0;
  float fold = 0.5 + uFoldOffset + 0.1 * sin(t);

  for(int i = 0; i < 7; i++) {
    p = abs(p - floor(p + fold)) - fold;
    float d2 = max(dot(p, p), 0.0001);
    float inv = (1.1 + kick * 0.15) / d2;
    p *= inv;
    s *= inv;
  }

  float dist = (length(p) - 0.8) / s;
  float ringGlow = uGlow / (abs(dist) + 0.002);
  ringGlow = pow(clamp(ringGlow, 0.0, 4.0), 1.2);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colGold = vec3(1.0, 0.8, 0.3);
  vec3 colWhite = vec3(1.0, 1.0, 1.0);

  vec3 col = ringGlow * mix(colCyan, colGold, sin(t + length(uv) * 4.0) * 0.5 + 0.5);
  col += colWhite * pow(clamp(ringGlow * 0.4, 0.0, 1.0), 3.0);
  col *= glowIntensity;

  if (hueShift > 0.001) {
    col = fract(col + hueShift);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
