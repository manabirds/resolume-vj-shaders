/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A pinprick neutron core spins along a canted axis, lancing twin needle-thin collimated jets through crisp elliptical magnetic pulse rings suspended in absolute blackness.",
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
  float kick = shapeAudio(uAudioLow);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  // Canted dipole tilt (approx 28 deg inclination)
  mat2 tilt = mat2(cos(0.48), -sin(0.48), sin(0.48), cos(0.48));
  vec2 p = tilt * uv;
  
  // Elliptical magnetic shell coordinates
  vec2 pEllipse = vec2(p.x, p.y * 1.5);
  float rShell = length(pEllipse);
  
  // Outward propagating shockwave rings
  float ringWave = sin(rShell * uRingFreq - t * 4.0);
  float shockRings = pow(max(ringWave, 0.0), 8.0) * exp(-rShell * 2.8) * (1.0 + kick * 2.0);
  
  // Rotating twin lighthouse beams
  float theta = atan(p.y, p.x);
  float beamSweep = theta - t * 3.0;
  float beams = pow(abs(cos(beamSweep * uBeamCount)), uBeamTightness) * smoothstep(0.01, 0.06, length(p));
  beams *= smoothstep(0.8, 0.0, length(p));
  
  // Neutron star pinpoint core
  float coreDist = length(uv);
  float starCore = 0.012 / (coreDist + 0.006) * (1.0 + kick * 3.0);
  
  // Palette synthesis: Ice-blue, Electric Cyan, Core White
  vec3 cCyan = vec3(0.0, 0.88, 1.0);
  vec3 cIce = vec3(0.65, 0.85, 1.0);
  vec3 cWhite = vec3(1.0);
  
  vec3 col = shockRings * cCyan * 1.8;
  col += beams * cIce * 2.2;
  col += starCore * cWhite;
  
  // ACES Filmic tonemapping
  col = clamp((col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14), 0.0, 1.0);
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
