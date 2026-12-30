/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous comet trails erupt radially outward from the perimeter of a pitch-black central eye, stretching into razor-sharp relativistic streaks as they race toward the frame edges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = shapeAudio(uAudioLow);

  if (r < uSpread) {
    gl_FragColor = vec4(0.0);
    return;
  }

  vec3 col = vec3(0.0);
  float sectorCount = 36.0 * uDensity;

  for (int layer = 0; layer < 3; layer++) {
    float fLayer = float(layer);
    float sec = theta * (sectorCount + fLayer * 8.0) / 6.2831853;
    float secId = floor(sec);
    float secGv = fract(sec) - 0.5;

    float rnd = hash11(secId * 13.37 + fLayer * 47.19);
    float zOffset = fract(rnd + loopT * (0.3 + fLayer * 0.15));
    float trailHead = uSpread + zOffset * zOffset * 0.95;

    float radialDist = r - trailHead;
    if (radialDist < 0.0 && radialDist > -uTrailLength * (0.3 + zOffset)) {
      float tFade = 1.0 - abs(radialDist) / (uTrailLength * (0.3 + zOffset));
      float latDist = abs(secGv) * r;
      float streak = smoothstep(0.0035, 0.0, latDist) * tFade;
      float glow = exp(-latDist * 80.0) * tFade * 0.4;

      vec3 cCyan = vec3(0.12, 0.9, 0.95);
      vec3 cViolet = vec3(0.7, 0.25, 0.95);
      vec3 trailCol = mix(cCyan, cViolet, rnd + hueShift);
      col += (trailCol * streak * 2.2 + glow * trailCol) * (1.0 + kick * 2.0);
    }
  }

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
