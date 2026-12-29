/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 45-degree isometric acoustic wave mesh ripples with rhythmic interference nodes across a darkened stage floor.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 20.0
    },
    {
      "NAME": "uAmplitude",
      "TYPE": "float",
      "DEFAULT": 0.14,
      "MIN": 0.02,
      "MAX": 0.35
    },
    {
      "NAME": "uNodeSize",
      "TYPE": "float",
      "DEFAULT": 0.025,
      "MIN": 0.005,
      "MAX": 0.06
    },
    {
      "NAME": "uAudioMid",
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
  float t = TIME * uSpeed;
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float amp = uAmplitude * (1.0 + 1.5 * audioMod);

  vec2 p = vec2(uv.x + uv.y, uv.y - uv.x) * 0.70710678 * uScale;
  float waveSum = 0.0;
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float phase = t * (0.5 + 0.1 * fi) + fi * 0.52359877;
    waveSum += sin(p.x * (0.5 + 0.1 * fi) + phase) * cos(p.y * (0.6 - 0.05 * fi) - phase);
  }
  
  waveSum = waveSum * amp / 3.0;
  
  float gridDist = length(fract(p * 0.5 - 0.5) - 0.5);
  float node = smoothstep(uNodeSize, uNodeSize * 0.2, gridDist);
  
  vec3 col = vec3(0.0);
  col += vec3(0.05, 0.4, 0.8) * abs(waveSum) * 2.5;
  col += vec3(0.2, 0.9, 1.0) * node * (0.8 + 1.2 * audioMod);
  col += vec3(0.9, 0.95, 1.0) * max(0.0, waveSum) * 0.5;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
