/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Curved luminous ribbon lines stream smoothly between twin electromagnetic poles while discharging periodic quantum pulses.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uPoleDist",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.2,
      "MAX": 1.2
    },
    {
      "NAME": "uFieldDensity",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 20.0
    },
    {
      "NAME": "uPulseRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p1 = vec2(-uPoleDist * 0.5, 0.0);
  vec2 p2 = vec2(uPoleDist * 0.5, 0.0);
  
  vec2 d1 = uv - p1;
  vec2 d2 = uv - p2;
  float r1 = max(dot(d1, d1), 1e-4);
  float r2 = max(dot(d2, d2), 1e-4);
  
  float psi = d1.y / r1 - d2.y / r2;
  float fieldVal = sin(psi * uFieldDensity + t * uPulseRate);
  
  float lineDist = abs(fract(psi * uFieldDensity * 0.15 - t * 0.2) - 0.5);
  float flux = smoothstep(uGlow, 0.0, lineDist) * (0.6 + 0.4 * fieldVal);
  
  vec3 col = mix(vec3(0.0, 0.4, 0.9), vec3(0.0, 0.9, 1.0), fieldVal * 0.5 + 0.5);
  col += vec3(1.0, 1.0, 1.0) * smoothstep(0.02, 0.0, abs(fieldVal) - 0.9) * (1.0 + audio * 2.0);
  col *= flux * uScale;
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
