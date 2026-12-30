/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested chamfered diamond wireframes ratchet outward along lateral wings, igniting sharp cross-shaped corner flares around a strictly guarded pitch-black center zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.6, "MAX": 2.0 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float lowKick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
  vec2 p = uv * uScale;
  float l1 = abs(p.x) + abs(p.y) * uAspectSkew;
  float wave = fract(l1 * 2.5 - sign(uDirection) * t * 0.8);
  float frame = smoothstep(0.08, 0.0, abs(wave - 0.5));
  float crossAxis = min(abs(p.x), abs(p.y));
  float flare = exp(-crossAxis * 35.0) * exp(-abs(l1 - 0.7) * 4.0) * uFlareGain;
  flare *= (1.0 + lowKick * 3.0);
  vec3 cCyan = vec3(0.0, 0.9, 1.0);
  vec3 cMag = vec3(0.85, 0.2, 0.9);
  vec3 cWhite = vec3(1.0);
  vec3 col = mix(cCyan, cMag, sin(l1 * 4.0 - t * 2.0) * 0.5 + 0.5) * (frame * 1.5 + frame * uGlow);
  col += cWhite * flare;
  col *= smoothstep(uCenterGap, uCenterGap + 0.06, r);
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
