/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyper-velocity comet trails erupt outward from the rim of a pitch-black central safe zone, stretching into luminous chromatic needles as they accelerate toward the edges.",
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
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float kick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.2 + 0.15 * sin(TIME * 4.0)), 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * (uSpeed + 0.6 * kick), 8.0);
  vec3 accum = vec3(0.0);

  for (int layer = 0; layer < 4; layer++) {
    float fLayer = float(layer);
    float numSectors = floor(18.0 * uDensity + fLayer * 8.0);
    float sector = floor((theta + 3.14159265) / 6.2831853 * numSectors);
    float sectorHash = hash(vec2(sector, fLayer * 13.7));
    
    float angularOffset = (sector + sectorHash) / numSectors * 6.2831853 - 3.14159265;
    float dTheta = abs(mod(theta - angularOffset + 3.14159265, 6.2831853) - 3.14159265) * r;

    float speedMult = 0.5 + 0.5 * sectorHash;
    float radialPhase = fract(tLoop * 0.25 * speedMult + sectorHash);
    float cometHead = uSpread + pow(radialPhase, 1.8) * 1.1;
    float cometTail = cometHead - uTrailLength * radialPhase;

    if (r >= cometTail && r <= cometHead) {
      float progress = (r - cometTail) / max(cometHead - cometTail, 1e-4);
      float streak = exp(-dTheta * (220.0 - fLayer * 30.0)) * pow(progress, 2.0);
      vec3 colLayer = mix(vec3(0.1, 0.5, 1.0), vec3(0.8, 0.2, 1.0), sectorHash);
      colLayer = mix(colLayer, vec3(1.0), pow(progress, 6.0));
      accum += colLayer * streak * (1.2 + 1.8 * kick);
    }
  }

  float centerSafe = smoothstep(uSpread * 0.8, uSpread * 1.15, r);
  accum *= centerSafe;

  accum = accum / (1.0 + accum);
  float luma = dot(accum, vec3(0.2126, 0.7152, 0.0722));
  accum *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accum, alpha);
}
