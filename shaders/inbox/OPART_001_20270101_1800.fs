/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking geometric arcs create a dizzying optical illusion that warps and breathes around a central focal point.",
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
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uBulge",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uArcFreq",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  float r = length(uv);
  float factor = 1.0 + uBulge * (1.0 / (r + 0.2) - 1.0);
  vec2 distortedUv = uv * factor * uScale;

  float theta = atan(distortedUv.y, distortedUv.x);
  float pattern = sin(r * uArcFreq - t + theta * 6.0);
  float line = smoothstep(0.4, 0.5, abs(pattern));

  vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), line) * uGlow;
  col *= smoothstep(uCenterDim, uCenterDim + 0.2, r);
  col = col / (1.0 + col);
  col = max(col - 0.02, 0.0);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
