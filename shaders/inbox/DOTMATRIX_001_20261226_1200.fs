/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased LED dot-matrix wave field pulses in rhythmic amplitude patterns across a pitch-black background, leaving ample breathing room for central elements.",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellFract = fract(gridUV) - 0.5;
  
  float distFromCenter = length(uv);
  float centerMask = smoothstep(0.15, 0.45, distFromCenter);
  
  float wave = sin(cellId.x * 0.2 + t) * cos(cellId.y * 0.2 - t) * 0.5 + 0.5;
  float amp = wave * (1.0 + audioKick * 1.5);
  
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellFract);
  float dotShape = smoothstep(radius, radius - 0.08, d);
  
  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), amp);
  col *= dotShape * centerMask;
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
