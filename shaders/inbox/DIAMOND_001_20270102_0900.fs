/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-thin diamond wireframe frames pulse outward around a guaranteed pitch-black center logo sanctuary while cross-shaped flares ignite at intersecting vertices.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 18.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  // L1-norm Rhombus coordinate
  float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;

  // Safe center zone clip
  float sanctuary = smoothstep(uCenterGap * 0.85, uCenterGap, l1);

  float dir = (uDirection >= 0.0) ? 1.0 : -1.0;
  float wave = fract(l1 * (uScale * 0.25) - t * dir * 0.6);
  float wire = exp(-abs(wave - 0.5) * 45.0);
  float halo = exp(-abs(wave - 0.5) * 12.0) * uGlow;

  // Diagonal intersection flares at rhombus vertices
  vec2 absUV = abs(uv);
  float crossAxis = min(absUV.x, absUV.y);
  float flare = exp(-crossAxis * 60.0) * exp(-l1 * 3.5) * uFlareGain * (1.0 + kick * 1.5);

  vec3 iceWhite = vec3(1.0, 0.98, 1.0);
  vec3 cyan = vec3(0.05, 0.8, 1.0);
  vec3 magenta = vec3(0.85, 0.15, 0.9);

  vec3 col = mix(cyan, magenta, clamp(wave, 0.0, 1.0)) * (wire * 1.5 + halo * 0.4);
  col += iceWhite * flare * 1.8;
  col *= sanctuary;

  col = col / (1.0 + col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
