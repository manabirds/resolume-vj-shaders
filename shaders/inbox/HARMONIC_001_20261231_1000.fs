/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked rows of taut luminous strings vibrate in crisp standing-wave harmonics across pitch blackness, splitting bass, mid, and treble energy into cleanly separated glowing filaments.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uStrings",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uHarmonics",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAmplitude",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.16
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
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec3 col = vec3(0.0);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    if (fi >= uStrings) continue;
    
    float rowY = (fi - uStrings * 0.5 + 0.5) * (0.8 / max(uStrings, 1.0));
    float audioWeight = (fi < uStrings * 0.33) ? bass : ((fi < uStrings * 0.66) ? mid : high);
    
    float stringEnv = sin(uv.x * 3.14159265);
    float wave = sin(uv.x * 3.14159265 * uHarmonics + t * (1.0 + fi * 0.2)) * stringEnv;
    wave *= (uAmplitude + audioWeight * 0.12);
    
    float d = abs(uv.y - (rowY + wave));
    float intensity = 0.003 / max(d, 0.0005);
    
    vec3 rowCol = mix(
      vec3(0.0, 0.8, 1.0),
      mix(vec3(0.6, 0.1, 0.9), vec3(1.0, 1.0, 1.0), fi / max(uStrings, 1.0)),
      fi / max(uStrings, 1.0)
    );
    
    col += rowCol * intensity * (1.0 + audioWeight * 2.0);
  }
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
