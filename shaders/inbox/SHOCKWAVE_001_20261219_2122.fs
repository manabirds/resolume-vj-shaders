/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves with chromatic dispersion on pitch-black background.",
  "CREDIT": "Expert VJ Shader",
  "CATEGORIES": ["SHOCKWAVE"],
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
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopT * 6.2831853;

  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    if (fi < uWaves) {
      float phaseOffset = fi * 0.5;
      float waveRadius = mod(t * 0.5 + phaseOffset, 2.0);
      waveRadius += audioBoost * 0.3;
      
      float noise = sin(angle * 12.0 + t * 2.0) * uJaggedness;
      float distR = abs(r - waveRadius + noise);
      
      float redSample = smoothstep(0.04, 0.0, distR - uDispersion);
      float greenSample = smoothstep(0.04, 0.0, distR);
      float blueSample = smoothstep(0.04, 0.0, distR + uDispersion);
      
      vec3 waveCol = vec3(redSample, greenSample * 0.8, blueSample);
      float falloff = 1.0 / (1.0 + waveRadius * waveRadius * 4.0);
      
      col += waveCol * falloff;
    }
  }

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
