/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked symmetrical V-shaped geometric chevron laser frames flank a clean pitch-black center logo safe zone, pulsing outward with crisp directional energy.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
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
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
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
      "DEFAULT": 0.2,
      "MIN": 0.05,
      "MAX": 0.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.2,
      "MAX": 0.6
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float loopProgress = mod(TIME * uSpeed * 0.5, 8.0) / 8.0;
  float t = loopProgress * 6.2831853 * uDirection;
  
  vec2 p = abs(uv);
  float chevronDist = abs(p.y - p.x * uSlope - t);
  float line = abs(fract(chevronDist / uSpacing) - 0.5) / fwidth(chevronDist / uSpacing);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float intensity = exp(-line * 1.5) * uGlow * (1.0 + audioBoost);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * intensity;
  
  // Center Safe Zone
  float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, length(uv));
  col *= centerMask;
  
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = 1.0;
  if (uAlphaMode) {
    col *= smoothstep(0.02, 0.08, lum);
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
