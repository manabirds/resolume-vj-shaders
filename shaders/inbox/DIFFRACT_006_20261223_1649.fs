/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern with sharp central laser beams and spectral spikes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.05
    },
    {
      "NAME": "uSlits",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.2,
      "MAX": 4.0
    },
    {
      "NAME": "uBeamSharpness",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.0,
      "MAX": 0.5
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
vec3 spectralDispersion(float x, float disp) {
  return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  float pattern = cos(theta * uSlits + t) * sin(r * uDispersion - t * 1.5);
  vec3 spec = spectralDispersion(pattern * 3.14159 - t, uDispersion);

  float laserBeam = smoothstep(0.03, 0.0, abs(uv.x)) + smoothstep(0.03, 0.0, abs(uv.y));
  float beam = pow(abs(pattern), uBeamSharpness) * (1.0 + audioKick * 3.0);

  vec3 col = spec * beam + vec3(1.0, 0.9, 0.8) * laserBeam * 1.2;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col *= (1.0 - smoothstep(0.0, uCenterDim + 0.01, r));

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
