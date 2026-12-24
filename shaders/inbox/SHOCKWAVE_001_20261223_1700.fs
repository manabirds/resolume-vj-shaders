/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves with chromatic dispersion on pure black.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uWaves",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 4.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.02,
      "MIN": 0.0,
      "MAX": 0.08
    },
    {
      "NAME": "uJaggedness",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.0,
      "MAX": 0.18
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
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 6.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  for(int i=0; i<4; i++) {
    if (float(i) < uWaves) {
      float phase = mod(t - float(i) * 1.5, 6.0);
      float radius = phase * 0.4 + audioBoost * 0.2;
      float noise = sin(a * 8.0 + float(i) * 3.0) * uJaggedness;
      float d = abs(r - radius + noise);
      
      float rChan = smoothstep(0.05 + uDispersion, 0.0, d);
      float gChan = smoothstep(0.05, 0.0, d);
      float bChan = smoothstep(0.05 - uDispersion, 0.0, d);
      
      col += vec3(rChan, gChan, bChan) * max(0.0, (1.0 - phase * 0.25));
    }
  }
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
