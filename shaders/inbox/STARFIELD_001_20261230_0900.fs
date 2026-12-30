/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-thin glowing comet spokes erupt radially from the perimeter of a protected pitch-black bullseye, stretching violently during hyperspace acceleration surges before braking into calm points.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash12(vec2 p) {
  p = fract(p * vec2(443.897, 441.423));
  p += dot(p, p.yx + 19.19);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float warpSurge = shapeAudio(uAudioLow) * 2.5 + shapeAudio(audioBass) * 1.5;
  float trailMult = uTrailLength * (1.0 + warpSurge * 1.8);

  vec3 col = vec3(0.0);
  float sectorCount = floor(36.0 * uDensity);
  float sNorm = (phi + 3.14159265359) / 6.2831853 * sectorCount;
  float sIdx = floor(sNorm);
  float sFrac = fract(sNorm) - 0.5;

  for (int layer = 0; layer < 4; layer++) {
    float fl = float(layer);
    float h = hash12(vec2(sIdx, fl * 17.3));
    float cycleTime = fract(t * 0.4 + h + fl * 0.25);
    float spokeR = uSpread + cycleTime * (1.5 - uSpread);

    float dr = r - spokeR;
    if (dr > -trailMult && dr < 0.05) {
      float tail = smoothstep(-trailMult, 0.0, dr);
      float spokeDist = length(vec2(sFrac * r * 0.35, dr * 0.4));
      float spokeGlow = exp(-spokeDist * 75.0) * tail;
      vec3 cTint = mix(vec3(0.0, 0.8, 1.0), vec3(0.7, 0.3, 1.0), h);
      col += cTint * spokeGlow * (1.0 + warpSurge * 2.0);
    }
  }

  col *= smoothstep(uSpread * 0.9, uSpread * 1.3, r);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
