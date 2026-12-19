/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural Digital Matrix Data Rain",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(float n) {
  return fract(sin(n) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float highHit = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);

  float colIndex = floor((uv.x + 1.0) * 0.5 * uColumns);
  float rnd = hash(colIndex * 13.37);

  vec3 col = vec3(0.0);
  if (rnd < uDensity) {
    float speedMod = 0.6 + hash(colIndex * 7.1) * 0.8;
    float yTravel = mod(uv.y + t * speedMod + rnd * 10.0, 2.0) - 1.0;
    float cellY = floor(yTravel * 45.0) / 45.0;
    float distToHead = -cellY;

    if (distToHead >= 0.0 && distToHead < uTailLength) {
      float tail = exp(-distToHead / (uTailLength * 0.45));
      float bitNoise = step(0.35, hash(floor(cellY * 45.0) + colIndex * 31.0));
      float isHead = smoothstep(0.04, 0.0, distToHead);

      vec3 headCol = vec3(0.8, 1.0, 0.95);
      vec3 tailCol = mix(vec3(0.0, 0.9, 0.5), vec3(0.0, 0.5, 0.8), hueShift);
      col = mix(tailCol * tail, headCol, isHead) * bitNoise;
      col *= (1.0 + highHit * 1.5);
    }
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
