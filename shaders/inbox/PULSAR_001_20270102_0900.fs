/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A hyper-bright rotating pulsar core sweeps twin symmetric lighthouse beams outward through expanding concentric shockwave rings against wide pitch-black space.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  // Expanding concentric shockwave rings
  float wave = sin(r * uRingFreq - t * 4.0);
  float shock = pow(max(wave, 0.0), 8.0) * exp(-r * 2.2);

  // Symmetric precessing beams
  float rot = t * 2.0;
  float beam = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness) * smoothstep(0.04, 0.35, r);

  // Hyper-bright central core glow
  float core = 0.015 / (r + 0.005) * (1.0 + kick * 2.0);

  vec3 cyan = vec3(0.05, 0.85, 1.0);
  vec3 ice = vec3(0.7, 0.9, 1.0);
  vec3 white = vec3(1.0);

  vec3 col = mix(cyan, ice, shock) * shock * 1.8;
  col += ice * beam * 2.5;
  col += mix(cyan, white, clamp(core * 0.5, 0.0, 1.0)) * core;

  col = acesApprox(col);
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
