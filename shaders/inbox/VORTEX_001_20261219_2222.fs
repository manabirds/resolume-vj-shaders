/*{
  "DESCRIPTION": "VORTEX_001 - Full-bleed dual counter-rotating plasma vortex v3 with spiral lightning arms and glowing singularity eye",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["VORTEX", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.78, 0.14, 1.0, 1.0] },
    { "NAME": "uColorEye", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.28, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = max(length(uv), 0.02);
  float ang = atan(uv.y, uv.x);
  float logR = log(r);

  // Primary clockwise vortex arms
  float s1 = (ang / 6.2831853 + 0.5) * uArms + logR * 2.2 - t * 0.85;
  float d1 = abs(fract(s1) - 0.5);
  float arm1 = exp(-d1 * 22.0) * 1.15 + exp(-d1 * 5.8) * 0.42;

  // Counter-rotating secondary fine filament arms
  float s2 = (ang / 6.2831853 + 0.5) * (uArms * 2.0) - logR * 3.1 + t * 0.65;
  float d2 = abs(fract(s2) - 0.5);
  float arm2 = exp(-d2 * 28.0) * 0.72 + exp(-d2 * 7.5) * 0.26;

  // Expanding pulse rings
  float ring = exp(-abs(fract(r * 4.5 - t * 1.6) - 0.5) * 24.0) * (0.45 + 0.55 * uAudioLow);
  float eye = exp(-r * 6.8) * (0.95 + 0.55 * uAudioLow);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(logR * 2.5 - t * 1.4)) * arm1;
  col += mix(uColorB.rgb, uColorA.rgb, 0.5 + 0.5 * cos(ang * 2.0 + t)) * arm2;
  col += mix(uColorEye.rgb, vec3(1.0), 0.5) * (eye + ring * 0.65) * (0.85 + 0.45 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
