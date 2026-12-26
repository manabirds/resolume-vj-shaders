/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An envelope-triggered CRT vector ring morphs fluidly between a smooth circle and a multi-pointed star with phosphor decay trails.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uPoints",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 3.0,
      "MAX": 9.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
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

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapedFft(audioBass * uAudioGain, TIME, 0.5);

  float morphVal = uMorph + 0.3 * sin(t);
  float starRadius = uCenterGap + 0.15 * (1.0 - morphVal) + 0.08 * morphVal * abs(cos(th * uPoints + t));
  starRadius += 0.05 * bass;

  float dist = abs(r - starRadius);
  float edge = smoothstep(0.015, 0.0, dist) * uGlow;
  
  vec3 col = vec3(1.0, 0.7, 0.28) * edge + vec3(0.13, 0.83, 0.93) * edge * 0.5;

  float safeMask = smoothstep(uCenterGap - 0.06, uCenterGap + 0.02, r);
  col *= safeMask;

  col = acesApprox(col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * safeMask;

  gl_FragColor = vec4(col, alpha);
}
