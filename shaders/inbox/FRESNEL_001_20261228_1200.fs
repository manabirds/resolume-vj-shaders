/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel lens rings with sharp sawtooth prism refraction bands pulse rhythmically around a dark center.",
  "INPUTS": [
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uRingDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSweepSpeed",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 2.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = TIME * uSweepSpeed;
  vec3 col = vec3(0.0);

  if (r > uCenterGap) {
    float ringPattern = fract(r * uRingDensity - t);
    float prism = smoothstep(0.0, 0.2, ringPattern) * smoothstep(0.4, 0.2, ringPattern);
    vec3 dispCol = vec3(sin(theta + t), cos(theta - t), sin(theta * 2.0)) * 0.5 + 0.5;
    col += dispCol * prism * (1.0 + uDispersion);
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
