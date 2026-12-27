/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lighthouse lens rings slice outward in crisp sawtooth prism bands while preserving a pitch-black circular safe zone at the center.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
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
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float t = mod(TIME * speed * 0.5, 8.0);
  float bass = shapedFft(audioBass, TIME, 1.0);
  float med = shapedFft(audioMed, TIME, 2.0);
  float high = shapedFft(audioHigh, TIME, 4.0);

  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float ringPhase = r * uRingDensity - t * uSweepSpeed * 2.0 + bass * 1.5;
  float sawtooth = fract(ringPhase);
  float prismEdge = abs(dFdx(sawtooth)) + abs(dFdy(sawtooth));
  float rim = smoothstep(0.85, 1.0, sawtooth) / max(prismEdge * 2.0, 1e-4);

  float sweepAngle = theta + t * uSweepSpeed * 0.5 + med * 1.5;
  float sweepBeam = pow(0.5 + 0.5 * cos(sweepAngle * 3.0), 4.0);

  vec3 col = vec3(0.0);
  float disp = uDispersion * (0.5 + 0.5 * high);
  col.r += rim * sweepBeam * (1.0 + disp);
  col.g += rim * sweepBeam;
  col.b += rim * sweepBeam * (1.0 - disp);

  col *= smoothstep(uCenterGap, uCenterGap + 0.08, r);
  col *= smoothstep(1.2, 0.6, r);

  col = acesApprox(col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
