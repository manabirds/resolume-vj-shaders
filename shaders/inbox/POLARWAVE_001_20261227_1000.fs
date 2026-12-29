/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Three concentric polar oscilloscope rings ripple with distinct harmonic standing-wave frequencies around a strictly dark central logo sanctuary.",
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
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uHarmonic",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 0.3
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = TIME * speed;
  float low = pow(clamp(shapedFft(uAudioLow, TIME, 1.0), 0.0, 1.0), 2.5);
  float mid = pow(clamp(shapedFft(uAudioMid, TIME, 2.0), 0.0, 1.0), 2.5);
  float high = pow(clamp(shapedFft(uAudioHigh, TIME, 4.0), 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float radiusOffset = 0.45 + float(i) * 0.2;
    float audioMod = (i == 0) ? low : ((i == 1) ? mid : high);
    float wave = radiusOffset + uWaveAmp * (1.0 + audioMod * 2.0) * sin(uHarmonic * theta + t * float(i + 1));
    float dist = abs(r - wave);
    float ring = smoothstep(0.02, 0.0, dist);
    vec3 ringCol = (i == 0) ? vec3(0.1, 0.8, 1.0) : ((i == 1) ? vec3(0.3, 0.2, 1.0) : vec3(1.0, 0.2, 0.8));
    col += ringCol * ring * uGlow;
  }

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? smoothstep(0.02, 0.08, luma) * 1.3 : 1.0;
  gl_FragColor = vec4(col, clamp(alpha, 0.0, 1.0));
}
