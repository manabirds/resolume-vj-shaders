/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans from bottom-edge emitters.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.y += 0.5;
  float t = mod(TIME * uSpeed, 6.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  for(int i=0; i<4; i++) {
    if (float(i) * 2.0 < uEmitterCount) {
      float offset = float(i) * 0.25 - 0.3;
      vec2 p = uv - vec2(offset, 0.0);
      float angle = atan(p.x, p.y);
      float r = length(p);
      
      float fan = sin(angle * uBeamDensity + t * 3.0 + float(i)) * 0.5 + 0.5;
      fan *= smoothstep(uFanSpread, 0.0, abs(p.x));
      
      col += vec3(0.0, 1.0, 0.8) * fan * (1.0 / (r * 2.0 + 0.5)) * (1.0 + audioBoost);
    }
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
