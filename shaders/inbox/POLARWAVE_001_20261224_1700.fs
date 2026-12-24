/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar oscilloscope standing-wave rings with center safe zone",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float phase = loopT * 6.2831853;
  float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float totalWave = 0.0;
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float rTarget = uCenterGap + 0.1 * (fi + 1.0) + uWaveAmp * sin(uHarmonic * theta + phase + fi) * (1.0 + audioLow);
    float d = abs(r - rTarget);
    totalWave += smoothstep(0.02, 0.0, d) / (fi + 1.0);
  }
  
  vec3 col = vec3(0.2, 0.8, 1.0) * totalWave * uGlow;
  col = col / (1.0 + col);
  
  float luma = max(col.r, max(col.g, col.b));
  col = mix(col, vec3(0.0), smoothstep(0.02, 0.08, luma) == 0.0 ? 1.0 : 0.0);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
