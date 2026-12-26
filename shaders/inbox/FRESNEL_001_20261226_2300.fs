/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric stepped Fresnel optical lens rings refract light through sharp sawtooth annular prism bands.",
  "INPUTS": [
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uRingDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSweepSpeed",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 2.5
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return pow(clamp(max(rawFft, idleLfo), 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);

  float t = mod(TIME * uSweepSpeed, 8.0) * 0.78539816;
  float bass = shapedFft(audioBass, TIME, 0.5);
  float high = shapedFft(audioHigh, TIME, 2.0);

  float steppedR = r * uRingDensity - t;
  float sawtooth = fract(steppedR);
  float rim = smoothstep(0.1, 0.0, abs(sawtooth - 0.5)) * (1.0 + bass);

  vec3 col = vec3(
    smoothstep(0.05, 0.0, abs(sawtooth - 0.5 - uDispersion * 0.1)),
    rim,
    smoothstep(0.05, 0.0, abs(sawtooth - 0.5 + uDispersion * 0.1))
  ) * (0.8 + high * 0.5);

  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
  col *= safeMask;

  col = acesApprox(col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * safeMask;

  gl_FragColor = vec4(col, alpha);
}
