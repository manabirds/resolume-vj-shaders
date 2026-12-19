/*{
  "DESCRIPTION": "Razor-sharp sweeping laser scan beams and stretched volumetric light streaks on pitch-black background (Layer 3 overlay).",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SCANBEAM"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
  float s = sin(a);
  float c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 acesFilm(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float kick = 1.0 + uAudioLow * 1.35;

  vec3 accum = vec3(0.0);
  int count = int(clamp(uBeamCount, 1.0, 16.0));

  for (int i = 0; i < 16; i++) {
    if (i >= count) break;
    float fi = float(i);
    float phase = fi * 0.7853981 + t * (0.45 + 0.12 * sin(fi * 1.7));

    // Sweeping rotation and lateral offset
    float angle = sin(phase * 0.7) * uSpread + fi * (PI / max(1.0, uBeamCount));
    vec2 p = rot(angle) * uv;

    // Lateral scan sweep
    float sweep = sin(t * 1.1 + fi * 2.13) * 0.35 * uSpread;
    float d = abs(p.y - sweep);

    // Stretched volumetric streak along beam axis
    float along = abs(p.x);
    float streak = exp(-along * 1.25);

    // Razor-sharp core + soft volumetric halo
    float core = exp(-d * uSharpness * (1.0 - uAudioLow * 0.25));
    float halo = exp(-d * (uSharpness * 0.22)) * 0.35;
    float intensity = (core + halo) * streak * kick;

    // Cool cyan-white-violet laser palette
    vec3 beamCol = mix(
      vec3(0.15, 0.75, 1.0),
      vec3(0.85, 0.45, 1.0),
      0.5 + 0.5 * sin(fi * 1.3 + t * 0.4)
    );
    beamCol = mix(beamCol, vec3(1.0), core * 0.65);

    accum += beamCol * intensity;
  }

  // ACES filmic tonemapping to prevent clipping at beam intersections
  vec3 col = acesFilm(accum);

  // Black-floor clipping for clean Layer 3 additive/alpha overlay
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float mask = smoothstep(0.015, 0.06, luma);
  col *= mask;

  float alpha = uAlphaMode ? clamp(luma * mask, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
