/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Iridescent liquid light refracted by vertical fluted glass ribs [Layer4 / Main Visual Loop]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosinePalette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(6.2831853 * (c * t + d));
}

vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  float ribCell = fract(uv.x * uRibs) - 0.5;
  float lensNorm = ribCell * 2.0;
  float refrOffset = lensNorm * abs(lensNorm) * uRefraction;

  vec2 sampleUV = uv + vec2(refrOffset, 0.0);
  vec2 fluidP = sampleUV * 2.2;
  float f = sin(fluidP.x + cos(fluidP.y + tLoop)) * 0.5;
  f += cos(fluidP.y * 1.5 + sin(fluidP.x * 1.2 - tLoop)) * 0.5;

  float tParam = (f + sampleUV.y * 0.4) * uIridescence + (tLoop * 0.15) + midPulse * 0.35;
  vec3 rCol = cosinePalette(tParam - 0.04);
  vec3 gCol = cosinePalette(tParam);
  vec3 bCol = cosinePalette(tParam + 0.04);
  vec3 col = vec3(rCol.r, gCol.g, bCol.b);

  float ribShade = 1.0 - abs(lensNorm) * 0.45;
  float ribEdge = smoothstep(0.48, 0.42, abs(ribCell));
  col *= ribShade * ribEdge;
  col = rgbHue(col, hueShift);
  col = col / (col + vec3(0.85));
  gl_FragColor = vec4(col, 1.0);
}
