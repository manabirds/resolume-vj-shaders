/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlaced mathematical rhodonea rose curves weave delicate glowing petal lacework across pure black as harmonic petal counts morph and counter-rotate smoothly.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float kick = pow(clamp(uAudioLow > 0.01 ? uAudioLow : (0.2 + 0.15 * sin(TIME * 2.6)), 0.0, 1.0), 2.5);

  vec3 accum = vec3(0.0);
  vec3 cCyan = vec3(0.05, 0.85, 1.0);
  vec3 cMagenta = vec3(1.0, 0.15, 0.8);
  vec3 cGold = vec3(1.0, 0.8, 0.2);

  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) continue;
    float fi = float(i);
    float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
    float rotTheta = theta + dir * tLoop * (0.3 + fi * 0.15);
    float petalK = uPetals + fi * 0.5;
    
    float radR = (0.35 + 0.06 * fi) * abs(cos(petalK * rotTheta)) + 0.05;
    radR *= (1.0 + 0.18 * kick);

    float d = abs(r - radR);
    float beam = uGlow / (d + 0.0015);

    vec3 layerCol = mix(cCyan, cMagenta, fi / 4.0);
    if (fi == 2.0) layerCol = mix(layerCol, cGold, 0.7);
    accum += layerCol * beam * (0.9 + 0.4 * sin(petalK * rotTheta));
  }

  // Inner safe void dampening
  accum *= smoothstep(0.03, 0.12, r);

  accum = accum / (1.0 + accum);
  float luma = dot(accum, vec3(0.2126, 0.7152, 0.0722));
  accum *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(accum.r, max(accum.g, accum.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(accum, alpha);
}
