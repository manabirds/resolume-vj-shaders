/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Opposing relativistic lighthouse cones sweep furiously out of a radiant star-core collar across pitch-black space, shedding razor-sharp concentric pulse rings with every crisp half-rotation.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float beatKick = shapeAudio(uAudioLow) * 2.2;
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float rot = loopProg * 6.2831853;

  // Outward propagating relativistic shockwave rings
  float ringWave = sin(r * uRingFreq - TIME * uSpeed * 3.5);
  float rings = pow(max(ringWave, 0.0), 8.0) * exp(-r * 2.4) * (1.0 + beatKick);

  // Symmetric opposing relativistic lighthouse beams
  float beamAng = abs(cos((theta - rot) * uBeamCount));
  float beams = pow(beamAng, uBeamTightness) * smoothstep(0.04, 0.35, r) * exp(-r * 1.5);

  // Central magnetar star core collar
  float core = exp(-r * 28.0) * (2.0 + beatKick * 3.0);
  float collarRing = exp(-abs(r - 0.065) * 70.0) * 1.8;

  vec3 colCoreWhite = vec3(1.0, 0.98, 0.95);
  vec3 colIceBlue = vec3(0.2, 0.65, 1.0);
  vec3 colCyan = vec3(0.05, 0.9, 0.95);

  vec3 col = rings * colCyan * 1.8;
  col += beams * colIceBlue * 2.2;
  col += (core + collarRing) * colCoreWhite;

  // ACES simple highlight compression
  col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
  col = clamp(col, 0.0, 1.0);

  // Black floor cutoff
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.4, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
