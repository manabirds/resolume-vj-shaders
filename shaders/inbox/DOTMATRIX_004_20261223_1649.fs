/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field on a pure pitch-black background with audio reactivity.",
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
  uv *= uGridScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 id = floor(uv);
  vec2 gv = fract(uv) - 0.5;

  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float distFromCenter = length(id / uGridScale);
  float wave = sin(distFromCenter * uWaveFreq * 10.0 - t * 3.0 + tCircle.x * 2.0);
  float amp = clamp((wave * 0.5 + 0.5) * (1.0 + audioMod * 1.5), 0.0, 1.0);

  float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float dotSdf = smoothstep(dotRadius + 0.05, dotRadius, length(gv));

  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.8, 1.0);
  vec3 magenta = vec3(1.0, 0.1, 0.6);
  vec3 white = vec3(1.0);

  vec3 dotColor = mix(cyan, magenta, amp);
  col += dotColor * dotSdf * (1.0 + amp * 2.0);
  col += white * float(amp > 0.8) * dotSdf * audioMod;

  col = col / (col + vec3(1.0));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
