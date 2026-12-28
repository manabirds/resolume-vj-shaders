/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stacked volumetric neon gates frame an explosive mainstage environment with synchronized light ribbons sweeping inward.",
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
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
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
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float r = max(abs(p.x), abs(p.y));
  float z = fract(r - t);
  
  float gate = smoothstep(0.05, 0.0, abs(z - 0.5) - 0.4);
  vec3 neon = mix(vec3(1.0, 0.1, 0.5), vec3(0.0, 0.8, 1.0), sin(z * 6.28 + t) * 0.5 + 0.5);
  
  col += neon * gate * uGlow * (1.0 + audioBoost * 2.0);
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
