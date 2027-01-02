/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MATRIX_003: Outrun Dual-Plane Cyber Grid rushing toward a segmented amber-magenta retro sun with floor and ceiling perspective wireframe planes, horizon bloom, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MATRIX", "CODE", "CYBERPUNK", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Grid Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uGridScale", "LABEL": "Grid Density", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.8, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Synth Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.08);
  vec3 col = mix(vec3(0.08, 0.012, 0.14), vec3(0.012, 0.004, 0.032), smoothstep(0.0, 0.55, abs(p.y)));

  vec3 magenta = vec3(1.56, 0.16, 0.78);
  vec3 cyan = vec3(0.08, 1.24, 1.62);
  vec3 sunGold = vec3(1.60, 0.92, 0.22);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Segmented retro horizon sun
  float sunR = length(p);
  float sunBody = smoothstep(0.24, 0.23, sunR);
  float stripeCut = smoothstep(0.0, 0.08, sin(p.y * 58.0 - t * 1.4) + 0.35 + p.y * 2.5);
  vec3 sunCol = mix(magenta, sunGold, smoothstep(-0.22, 0.22, p.y));
  col += sunCol * sunBody * (p.y > 0.02 ? 1.0 : stripeCut) * 1.15;
  col += mix(magenta, sunGold, 0.4) * exp(-sunR * 4.2) * (0.48 + uAudioBass * 0.28);

  // Dual-plane perspective wireframe grids (floor y < -0.05, ceiling y > 0.05)
  float ay = abs(p.y);
  if (ay > 0.04) {
    float depth = 0.28 / max(ay - 0.02, 0.006);
    vec2 gUv = vec2(p.x * depth, depth + t * (2.6 + uAudioBass * 1.3)) * uGridScale;
    vec2 gf = abs(fract(gUv) - 0.5);
    float aa = max(px * depth * 2.2, 0.022);
    float line = smoothstep(aa + 0.035, 0.005, min(gf.x, gf.y));
    float fade = exp(-depth * 0.11) * smoothstep(0.04, 0.14, ay);
    vec3 gCol = p.y < 0.0 ? magenta : cyan;
    col += gCol * line * fade * 1.18 * hiBoost;
  }

  // Horizon razor laser line
  col += vec3(1.58, 1.48, 1.64) * (1.0 - smoothstep(0.0, px * 2.0, abs(p.y) - 0.003)) * 0.85 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
