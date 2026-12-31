/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric diamond wireframe frames step outward around a pristine pitch-black central logo cutout, igniting pinpoint flare bursts wherever orthogonal intersections sharpen and pulse.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float rCenter = length(uv);
  float mask = smoothstep(uCenterGap, uCenterGap + 0.05, rCenter);

  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float dir = sign(uDirection);
  if (dir == 0.0) dir = 1.0;

  float bLow = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float bHigh = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

  float l1 = (abs(uv.x) + abs(uv.y) * uAspectSkew) * 3.5;
  float scroll = l1 - dir * tLoop * 1.5;
  float fr = abs(fract(scroll) - 0.5);
  float wire = smoothstep(0.08, 0.0, fr / max(fwidth(scroll), 0.001));

  float axisDist = min(abs(uv.x), abs(uv.y));
  float flare = exp(-axisDist * 60.0) * exp(-fr * 30.0) * uFlareGain * (1.0 + bLow * 2.5);

  vec3 colBase = 0.5 + 0.5 * cos(vec3(0.1, 0.4, 0.8) * 6.283 + l1 * 0.4 + hueShift * 6.283);
  vec3 col = (colBase * wire * 1.6 + vec3(1.0, 0.95, 0.8) * flare * 2.0) * mask * uGlow;
  col += vec3(0.4, 0.0, 0.5) * wire * bHigh * 1.5;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
