/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber Data Stream & RGB Displacement Glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "columnDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 80.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "splitDist", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulseAmp * (1.0 + audioBass);

  // Fast Data Column Grid
  vec2 gridUV = vec2(uv.x * columnDensity, uv.y * 16.0);
  float colId = floor(gridUV.x);
  float rowId = floor(gridUV.y - (tLoop * 4.0 + sin(colId) * 12.0));

  float rnd = hash(vec2(colId, rowId));
  float isLead = step(0.92, rnd);
  float isTrail = step(0.70, rnd) * (1.0 - isLead);

  // Horizontal Glitch Shift Slices
  float slice = floor(uv.y * 18.0);
  float glitchShift = 0.0;
  if (fract(sin(slice * 88.3 + floor(tLoop * 6.0)) * 54.2) > (0.8 - beat * 0.2)) {
    glitchShift = (hash(vec2(slice, floor(tLoop * 8.0))) - 0.5) * splitDist * 2.5 * glitchIntensity;
  }
  uv.x += glitchShift;

  // Sharp neon symbols with RGB Split
  float charMask = step(0.3, fract(gridUV.x)) * step(0.25, fract(gridUV.y));
  vec3 col = vec3(0.0);

  vec3 cCyan = vec3(0.0, 1.0, 0.85);
  vec3 cMag = vec3(1.0, 0.08, 0.55);
  vec3 cWhite = vec3(1.0, 1.0, 1.0);

  col += cCyan * (isTrail * charMask * 0.7);
  col += cWhite * (isLead * charMask * 1.5);

  // Center prominent RGB chromatic split frames
  float boxD = abs(max(abs(uv.x) - 0.45, abs(uv.y) - 0.28));
  float boxGlow = 0.002 / (boxD * boxD + 0.0006);
  col.r += boxGlow * (1.0 + beat);
  col.b += (0.002 / (abs(boxD - splitDist) * abs(boxD - splitDist) + 0.0006)) * glitchIntensity;

  col = col / (1.0 + col * 0.7);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
