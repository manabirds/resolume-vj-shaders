/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans from bottom-edge emitters for Layer 3.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uEmitterCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uFanSpread",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uBeamDensity",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 14.0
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
    }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioHigh = shapeAudio(uAudioHigh);

  vec2 origin = vec2(0.0, -0.5);
  vec2 dir = uv - origin;
  float angle = atan(dir.x, dir.y);
  
  vec3 col = vec3(0.0);
  int maxEmit = int(uEmitterCount + 0.5);

  for (int i = 0; i < 4; i++) {
    if (float(i) >= float(maxEmit) * 0.5) continue;
    float fi = float(i);
    float swing = sin(t + fi * 1.5) * uFanSpread;
    float beamAngle = angle - swing;
    
    float beam = pow(abs(cos(beamAngle * uBeamDensity)), 20.0);
    col += vec3(0.1, 0.9, 0.6) * beam * (1.0 + audioHigh * 3.0);
  }

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
