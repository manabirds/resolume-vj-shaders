/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic RGB split glitch waves and high-speed neon cyber data streams with full-screen impact.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "splitIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "glitchSliceFeq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryGlitchCol", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentGlitchCol", "TYPE": "color", "DEFAULT": [1.0, 0.12, 0.45, 1.0] }
  ]
}*/
float hash1(float n) { return fract(sin(n) * 43758.5453123); }

float dataChar(vec2 p, float seed) {
  vec2 grid = fract(p * 4.0) - 0.5;
  float h = hash1(dot(floor(p * 4.0), vec2(17.3, 61.9)) + seed);
  return (abs(grid.x) < 0.35 && abs(grid.y) < 0.35 && h > 0.45) ? 1.0 : 0.0;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatSnap = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (audioBass * 0.7 + 0.2);

  // Seamless cyclic horizontal displacement slices
  float sliceId = floor((uv.y + 1.0) * glitchSliceFeq);
  float sliceOffset = sin(sliceId * 3.7 + t * 4.0) * cos(sliceId * 1.8 + t * 2.0);
  float sliceActive = step(0.68, sin(sliceId * 9.1 + t * 6.0));
  vec2 gUv = uv;
  gUv.x += sliceOffset * sliceActive * 0.08 * splitIntensity;

  // RGB Chromatic Aberration Displacement
  float shiftAmt = (0.025 * splitIntensity + beatSnap * 0.035);
  vec2 uvR = gUv + vec2(shiftAmt, 0.0);
  vec2 uvG = gUv;
  vec2 uvB = gUv - vec2(shiftAmt, 0.0);

  // Scrolling Cyber Data Matrix Stream
  float scrollY = mod(TIME * speed * 2.2, 8.0);
  vec2 stPos = vec2(gUv.x * 12.0 * streamDensity, gUv.y * 6.0 + scrollY);
  float stream = dataChar(stPos, floor(stPos.x));

  // Neon Grid Horizon & Digital Laser Scanlines
  float scanline = sin((gUv.y + scrollY * 0.1) * 320.0) * 0.12;
  float beamWarp = sin(gUv.x * 6.0 + sin(gUv.y * 10.0 + t)) * 0.5;

  vec3 rCol = primaryGlitchCol.rgb * (dataChar(vec2(uvR.x * 12.0 * streamDensity, uvR.y * 6.0 + scrollY), 1.2) + beamWarp * 0.4);
  vec3 gCol = vec3(0.1, 0.85, 0.4) * (dataChar(vec2(uvG.x * 12.0 * streamDensity, uvG.y * 6.0 + scrollY), 3.4));
  vec3 bCol = accentGlitchCol.rgb * (dataChar(vec2(uvB.x * 12.0 * streamDensity, uvB.y * 6.0 + scrollY), 7.8) + beamWarp * 0.4);

  vec3 outCol = vec3(rCol.r * 1.2, gCol.g * 1.1, bCol.b * 1.3) + scanline;
  outCol += mix(primaryGlitchCol.rgb, accentGlitchCol.rgb, 0.5 + 0.5 * sin(gUv.y * 8.0 + t + hueShift * 6.28)) * stream * 1.2;

  gl_FragColor = vec4(clamp(outCol, 0.0, 1.0), 1.0);
}
