/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Smooth parametric Lissajous knots weave endlessly through harmonic frequency ratios while multi-phase ghost trails dissolve gracefully into surrounding pitch-black negative space. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uFreqA",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uFreqB",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audioBoost = shapeAudio(uAudioMid) * 2.0;

  vec3 col = vec3(0.0);
  float minDist = 10.0;
  
  for (int i = 0; i < 24; i++) {
    float ft = t + float(i) * 0.05;
    float px = sin(uFreqA * ft) * 0.45;
    float py = sin(uFreqB * ft + 0.5) * 0.45;
    float d = length(uv - vec2(px, py));
    minDist = min(minDist, d);
  }
  
  float curve = uGlow / (minDist + 0.002);
  vec3 mint = vec3(0.1, 1.0, 0.7);
  vec3 cyan = vec3(0.0, 0.8, 1.0);
  
  col = mix(mint, cyan, sin(t) * 0.5 + 0.5) * curve * (1.0 + audioBoost);

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
