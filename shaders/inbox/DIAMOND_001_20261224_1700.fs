/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested razor-sharp geometric diamond wireframe frames",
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
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uAspectSkew",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "uFlareGain",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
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
  uv *= uScale;
  
  float l1Norm = abs(uv.x) + abs(uv.y) * uAspectSkew;
  if (l1Norm < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float dDiamond = abs(fract(l1Norm * 4.0 - loopT) - 0.5);
  float wire = smoothstep(0.05, 0.01, dDiamond);
  
  vec3 col = vec3(0.9, 0.3, 1.0) * wire * uGlow * (1.0 + audioBoost * uFlareGain);
  col = (1.0 - exp(-col * 1.3));
  
  float luma = max(col.r, max(col.g, col.b));
  col = mix(col, vec3(0.0), smoothstep(0.02, 0.08, luma) == 0.0 ? 1.0 : 0.0);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
