/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp laser beams fire inward from symmetrical corner and side emitters, igniting intense additive flare nodes wherever sweeping beams cross in pitch-black space.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uSweepAmp",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uBeamWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uEmitterSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;

  float t = TIME * speed;
  float bass = pow(clamp(shapedFft(uAudioLow, TIME, 1.0), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float angle = float(i) * 1.5707963 + sin(t * 0.5 + float(i)) * uSweepAmp;
    vec2 rayDir = vec2(cos(angle), sin(angle));
    float d = abs(dot(uv, vec2(-rayDir.y, rayDir.x)));
    float beam = smoothstep(uBeamWidth, 0.0, d);
    vec3 beamCol = (i == 0) ? vec3(0.1, 0.9, 1.0) : ((i == 1) ? vec3(1.0, 0.2, 0.8) : vec3(0.3, 1.0, 0.2));
    col += beamCol * beam * uGlow * (1.0 + bass);
  }

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) * 1.3 : 1.0;
  gl_FragColor = vec4(col, clamp(alpha, 0.0, 1.0));
}
