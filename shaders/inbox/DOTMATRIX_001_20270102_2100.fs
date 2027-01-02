/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A dense matrix of anti-aliased LED points modulates in size to form rolling interference wave topologies.",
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uGridScale;
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  
  float amp = sin(length(id) * 0.2 - t * uWaveFreq) * 0.5 + 0.5;
  amp += audio * 0.4;
  
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(f);
  float dotMask = smoothstep(radius, radius - 0.08, d);
  
  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.2, 0.8), amp);
  col *= dotMask * (1.0 + audio * 1.5);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
