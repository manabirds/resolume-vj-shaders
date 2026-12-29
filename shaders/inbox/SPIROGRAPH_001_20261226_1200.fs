/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A transparent sacred epitrochoid and hypotrochoid nested curve halo glows with thin-film iridescent light, maintaining a guaranteed center logo safe zone.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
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
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.75
    },
    {
      "NAME": "uHarmonicRatio",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 3.0,
      "MAX": 11.0
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float harmonic = sin(th * uHarmonicRatio + t) * 0.15;
  float curveDist = abs(r - (uCenterGap + harmonic));
  float halo = exp(-curveDist * 25.0) * uGlow;
  
  vec3 col = vec3(0.5 + 0.5 * cos(t + vec3(0.0, 1.0, 2.0))) * halo;
  
  // Center safe zone
  float safeMask = smoothstep(uCenterGap - 0.1, uCenterGap, r);
  col *= safeMask;
  
  col = (1.0 - exp(-col * 1.3));
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
