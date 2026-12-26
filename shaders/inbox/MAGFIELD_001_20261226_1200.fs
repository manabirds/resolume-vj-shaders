/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Symmetrical magnetic dipole field lines radiate in smooth analytical arcs from twin poles separated across the horizontal axis over a pure pitch-black field. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.2
    },
    {
      "NAME": "uPoleDist",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uFieldDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * speed, 8.0);
  float low = shapedFft(uAudioLow, TIME, 2.0);

  vec2 p1 = vec2(-uPoleDist, 0.0);
  vec2 p2 = vec2(uPoleDist, 0.0);
  float r1 = max(length(uv - p1), 1e-4);
  float r2 = max(length(uv - p2), 1e-4);
  
  float potential = (uv.x / (r1 * r1)) - (uv.x / (r2 * r2));
  float fieldVal = abs(sin(potential * uFieldDensity + t * uPulseRate * 2.0 + pow(low, 2.5) * 3.0));
  float lineMask = smoothstep(0.15, 0.0, fieldVal);

  vec3 col = vec3(0.0, 0.7, 1.0) * lineMask * (uGlow * 10.0);
  col += vec3(0.8, 0.2, 0.9) * lineMask * 0.4;

  float luma = dot(col, vec2(0.2126, 0.7152).xyx);
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
