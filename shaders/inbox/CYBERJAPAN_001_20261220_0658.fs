/*{
  "DESCRIPTION": "[Layer4 / Main Loop] Neo-Tokyo Cyber Japan Torii gate silhouette, glowing synthwave sun, and perspective neon laser grid.",
  "CREDIT": "VJ Local Generator (CYBERJAPAN)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "CYBERJAPAN", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uSunSize", "TYPE": "float", "DEFAULT": 0.34, "MIN": 0.15, "MAX": 0.6 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float horizon = -0.06;
  vec3 col = mix(vec3(0.04, 0.01, 0.12), vec3(0.24, 0.02, 0.28), smoothstep(0.6, horizon, uv.y));

  // Synthwave crimson-gold sun with retro scan slices
  vec2 sunP = uv - vec2(0.0, 0.14);
  float sunD = length(sunP) - (uSunSize + bass * 0.05);
  float sunMask = smoothstep(0.012, -0.012, sunD);
  float slice = smoothstep(0.0, 0.18, sin(uv.y * 55.0 - t * 2.5) + (uv.y - 0.04) * 4.5);
  vec3 sunCol = mix(vec3(1.0, 0.12 + 0.083, 0.45), vec3(1.0, 0.88, 0.22), clamp((uv.y - horizon) * 2.4, 0.0, 1.0));
  col += sunCol * sunMask * slice * 1.45;
  col += vec3(1.0, 0.2, 0.55) * exp(-max(0.0, sunD) * 7.5) * (0.65 + bass * 0.8);

  // Perspective neon ground grid
  if (uv.y < horizon) {
    float z = 0.24 / max(0.015, horizon - uv.y);
    float gx = abs(fract(uv.x * z * 0.75 + 0.5) - 0.5);
    float gz = abs(fract(z * (uGridScale * 0.15) - t * 1.6) - 0.5);
    float lineX = exp(-gx * 28.0);
    float lineZ = exp(-gz * 22.0);
    float fog = exp(-z * 0.16);
    vec3 gridCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.12, 0.72), clamp(z * 0.12, 0.0, 1.0));
    col = vec3(0.02, 0.01, 0.06) + gridCol * (lineX + lineZ) * fog * (1.2 + hi * 0.9);
  }
  col += vec3(0.0, 0.95, 1.0) * exp(-abs(uv.y - horizon) * 55.0) * 1.1;

  // Iconic Torii Gate silhouette + vermilion neon rim
  vec2 tp = vec2(abs(uv.x), uv.y - horizon);
  float pillar = sdBox(tp - vec2(0.24, 0.18), vec2(0.026, 0.20));
  float topBar = sdBox(tp - vec2(0.0, 0.37 + 0.03 * tp.x * tp.x * 4.0), vec2(0.42, 0.028));
  float subBar = sdBox(tp - vec2(0.0, 0.29), vec2(0.32, 0.018));
  float centerPost = sdBox(tp - vec2(0.0, 0.33), vec2(0.018, 0.04));
  float torii = min(min(pillar, topBar), min(subBar, centerPost));

  float toriiFill = smoothstep(0.006, -0.006, torii);
  float toriiRim = exp(-abs(torii) * 95.0) * (1.1 + bass * 1.4);
  col = mix(col, vec3(0.05, 0.01, 0.03), toriiFill * 0.92);
  col += vec3(1.0, 0.18, 0.12) * toriiRim;

  gl_FragColor = vec4(acesFilm(col), 1.0);
}
