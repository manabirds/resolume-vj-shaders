/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked V-shaped laser chevron frames flank an open pitch-black center logo zone on both sides, driving sharp parallel energy pulses inward or outward in synchronized direction reversals.",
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
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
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
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "uSpacing",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.1,
      "MAX": 0.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = vec2(abs(uv.x), uv.y);
  float chevron = abs(p.y) - uSlope * abs(p.x - uCenterGap);
  float pattern = abs(mod(chevron + t * 0.5, uSpacing) - uSpacing * 0.5);
  
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float lineVal = uGlow / max(pattern, 0.001) * (1.0 + audioMod * 0.8);
  
  vec3 col = vec3(0.0, 0.9, 1.0) * lineVal * smoothstep(uCenterGap, uCenterGap + 0.05, p.x);
  col = col / (1.0 + col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
