/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinitely nested tangent circle rings blossom inside a luminous Apollonian gasket over pure blackness as smooth conformal inversion spirals pull outer arcs inward.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uFoldOffset",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -0.5,
      "MAX": 0.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.004,
      "MAX": 0.04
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float rot = t * 0.15;
  mat2 rotM = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
  p = rotM * p;
  
  float s = 1.0;
  float minDst = 10.0;
  
  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + 0.5 + uFoldOffset)) - 0.5;
    float r2 = max(dot(p, p), 0.0001);
    p *= (1.8 + audioMod * 0.3) / r2;
    s *= (1.8 + audioMod * 0.3) / r2;
    minDst = min(minDst, length(p) / s);
  }
  
  float ring = abs(sin(minDst * 35.0 - t * 2.0));
  float glow = smoothstep(uGlow * 3.0, 0.0, ring);
  
  vec3 col = vec3(0.0, 0.85, 1.0) * glow * 1.5;
  col += vec3(1.0, 0.7, 0.1) * smoothstep(0.05, 0.0, minDst);
  col += vec3(0.9, 0.95, 1.0) * pow(glow, 3.0);
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
