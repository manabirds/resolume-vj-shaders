/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A transparent sacred epitrochoid nested curve halo displays thin-film iridescent interference colors while preserving a clean center logo zone.",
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
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float wave = sin(a * uHarmonicRatio + t) * 0.15;
  float curveDist = abs(r - (0.5 + wave));
  
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
  float line = smoothstep(0.03, 0.005, curveDist) * safeMask;
  
  vec3 col = vec3(0.1, 0.8, 1.0) * line * uGlow;
  col += vec3(0.9, 0.2, 0.8) * line * 0.6 * (0.5 + 0.5 * sin(t + a));
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
