/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pulsar concentric shockwave rings, symmetric rotating beams, and glowing star core on pure black background.",
  "CREDIT": "VJ Local Generator (PULSAR)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "PULSAR", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 20.2, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 36.1, "MIN": 10.0, "MAX": 120.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

#define PI 3.14159265359

vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  // Outward concentric shockwave rings (exponential sharpening)
  float s1 = sin(r * uRingFreq - t * 3.2);
  float s2 = sin(r * (uRingFreq * 0.5) - t * 2.1 + 1.2);
  float ring1 = pow(max(s1, 0.0), 8.0) * exp(-r * 1.45);
  float ring2 = pow(max(s2, 0.0), 10.0) * exp(-r * 1.85) * 0.65;
  float rings = (ring1 + ring2) * (1.0 + kick * 1.8);

  // Symmetric rotating beams (constant loop of 2 harmonic fans)
  float rot = t * 0.65;
  float beamA = pow(abs(cos((theta - rot) * floor(uBeamCount + 0.5))), uBeamTightness);
  float beamB = pow(abs(cos((theta + rot * 0.7) * floor(uBeamCount + 0.5) + PI * 0.5)), uBeamTightness * 1.4) * 0.55;
  float beams = (beamA + beamB) * exp(-r * 1.15) * (0.9 + kick * 1.2);

  // Central reciprocal star core
  float core = (0.018 + kick * 0.028) / (r * r + 0.0045);
  float halo = 0.075 / (r + 0.09);

  // Electric cyan -> ice blue -> pure white palette
  vec3 cyan = vec3(0.08 + 0.15, 0.86, 1.0);
  vec3 ice  = vec3(0.35, 0.65, 1.0);
  vec3 col = cyan * rings * 1.7 + ice * beams * 1.5 + mix(cyan, vec3(1.0), 0.75) * (core * 0.32 + halo * 0.45);
  col += vec3(1.0) * pow(clamp(ring1 * beamA, 0.0, 1.0), 0.6) * 0.9;

  // Soft outer vignette to preserve wide negative space
  col *= smoothstep(0.95, 0.25, r);
  col = acesFilm(col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float mask = smoothstep(0.02, 0.08, luma);
  col *= mask;

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
