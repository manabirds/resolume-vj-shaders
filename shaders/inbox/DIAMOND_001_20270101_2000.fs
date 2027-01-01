/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-sharp quadrilateral frames expand outward in precise rhythmic steps while maintaining a pitch-black central sanctuary for branding.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true}
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.5, 8.0) * uDirection;
  float l1 = abs(uv.x) + abs(uv.y) * uAspectSkew;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, l1);
  
  float wave = fract(l1 * uScale - t);
  float d = abs(wave - 0.5);
  float w = fwidth(l1 * uScale);
  float line = smoothstep(w + 0.02, 0.0, d);
  
  float cornerFlare = pow(max(0.0, 1.0 - l1 * 1.5), 2.0) * uFlareGain * (1.0 + audioKick * 2.0);
  
  vec3 col = vec3(0.0);
  col += vec3(0.1, 0.8, 1.0) * line * uGlow * safeMask;
  col += vec3(0.9, 0.2, 0.8) * cornerFlare;
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
