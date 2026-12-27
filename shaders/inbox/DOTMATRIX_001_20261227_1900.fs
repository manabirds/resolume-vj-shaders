/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased LED dot-matrix wave field pulses across a pure pitch-black background with wide negative space for Layer 3 overlays.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGridScale",
      "TYPE": "float",
      "DEFAULT": 36.0,
      "MIN": 16.0,
      "MAX": 72.0
    },
    {
      "NAME": "uWaveFreq",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDotContrast",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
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
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellFrac = fract(gridUV) - 0.5;
  
  float distFromCenter = length(uv);
  float wave = sin(distFromCenter * uWaveFreq * 6.28318 - t) * 0.5 + 0.5;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
  
  float amp = wave + audioBoost * (1.0 - smoothstep(0.0, 0.5, distFromCenter));
  float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  
  float d = length(cellFrac);
  float aa = fwidth(d);
  float dotShape = 1.0 - smoothstep(dotRadius - aa, dotRadius + aa, d);
  
  vec3 col = mix(vec3(0.0, 0.6, 0.9), vec3(0.1, 0.9, 1.0), amp);
  if (amp > 0.75) {
    col = mix(col, vec3(1.0, 0.2, 0.8), (amp - 0.75) * 4.0);
  }
  if (amp > 0.9) {
    col += vec3(1.0, 1.0, 1.0) * (amp - 0.9) * 5.0;
  }
  
  col *= dotShape;
  col = col / (col + vec3(1.0));
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
