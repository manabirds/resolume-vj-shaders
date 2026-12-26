/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves rip outward from a central ignition point, accompanied by sharp chromatic dispersion spikes and distortion ripples.",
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
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    if (float(i) >= uWaves) continue;
    float fi = float(i);
    float waveRadius = fract(t * 0.4 + fi * 0.25) * 0.7;
    float noiseDisp = sin(theta * 12.0 + t * 2.0) * uJaggedness;
    
    float dR = abs(r - (waveRadius + noiseDisp));
    float dG = abs((r - uDispersion) - (waveRadius + noiseDisp));
    float dB = abs((r + uDispersion) - (waveRadius + noiseDisp));
    
    float inten = smoothstep(0.03, 0.0, dR) * (1.0 - waveRadius / 0.7);
    col.r += smoothstep(0.02, 0.0, dR) * (1.0 + audio * 2.0);
    col.g += smoothstep(0.02, 0.0, dG) * (1.0 + audio * 2.0);
    col.b += smoothstep(0.02, 0.0, dB) * (1.0 + audio * 2.0);
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
