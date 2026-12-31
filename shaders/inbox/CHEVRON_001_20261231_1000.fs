/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp twin arrays of angled chevron laser beams stand guard along both viewport flanks around an empty central sanctuary, propelling alternating convergent and divergent light sweeps along sharp mitered edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.6,
      "MAX": 2.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.012,
      "MIN": 0.002,
      "MAX": 0.04
    },
    {
      "NAME": "uSlope",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uSpacing",
      "TYPE": "float",
      "DEFAULT": 0.25,
      "MIN": 0.1,
      "MAX": 0.6
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.2,
      "MAX": 0.7
    },
    {
      "NAME": "uDirection",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": -1.0,
      "MAX": 1.0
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  uv *= uScale;
  vec2 p = vec2(abs(uv.x), uv.y);
  
  float audioBass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float centerMask = smoothstep(uCenterGap - 0.1, uCenterGap + 0.1, p.x);
  
  float chevronD = abs(p.y) - (p.x * uSlope);
  float wave = fract((chevronD + t * 0.5 * uDirection) / uSpacing);
  float line = smoothstep(0.02, 0.0, abs(wave - 0.5) - 0.15);
  
  vec3 col = vec3(0.0, 0.7, 1.0) * line * centerMask * (1.0 + audioBass * 1.5);
  col += vec3(0.8, 0.2, 1.0) * smoothstep(0.015, 0.0, abs(chevronD)) * centerMask;
  col += vec3(1.0) * smoothstep(0.005, 0.0, abs(chevronD)) * centerMask;
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
