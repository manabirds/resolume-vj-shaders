/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp beveled rhombus brackets stack tightly around a protected pitch-black central sanctuary, breathing asymmetrically as pinpoint diamond sparks leap sequentially between outer mitered vertices.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.2, "MAX": 0.7 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(uScale, 0.1);
  
  float kick = shapeAudio(uAudioLow);
  float high = shapeAudio(uAudioHigh);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  // Manhattan L1 distance metric for rhombus contour
  float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;
  
  // Guaranteed pitch black center logo sanctuary
  float safeGap = max(uCenterGap, 0.35) * (1.0 + kick * 0.12);
  if (l1 < safeGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  // Inward/outward breathing waves
  float dir = sign(uDirection) == 0.0 ? 1.0 : sign(uDirection);
  float wave = fract((l1 - safeGap) * 4.5 - dir * tLoop * 0.5);
  
  float fw = max(fwidth(wave), 0.001);
  float frameLine = smoothstep(0.06 + fw, 0.06 - fw, abs(wave - 0.5));
  float frameGlow = exp(-abs(wave - 0.5) * 22.0) * uGlow;
  
  // Diagonal intersection & corner miter detection
  float cornerAlign = abs(abs(uv.x) - abs(uv.y) * uAspectSkew);
  float cornerSparks = exp(-cornerAlign * 45.0) * smoothstep(safeGap, safeGap + 0.3, l1);
  cornerSparks *= (1.0 + high * 2.5) * uFlareGain;
  
  // Color layering: Ice-white, Cyan, Magenta-violet accents
  vec3 cCyan = vec3(0.0, 0.88, 1.0);
  vec3 cViolet = vec3(0.9, 0.15, 0.8);
  vec3 cWhite = vec3(1.0);
  
  vec3 col = frameLine * cCyan * 1.5 + frameGlow * mix(cCyan, cViolet, wave);
  col += cornerSparks * cWhite * 2.0;
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
