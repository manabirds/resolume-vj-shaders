/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian gasket fractal with glowing tangent-circle rings on pure pitch-black background.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec3 col = vec3(0.0);
  vec2 p = uv;
  float s = 1.0;

  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float scaleMod = 1.0 + audioMod * 0.4;

  for (int i = 0; i < 7; i++) {
    p = abs(p - floor(p + 0.5 + tCircle * 0.1)) - 0.5;
    float dotp = dot(p, p);
    float r2 = max(dotp, 0.0001);
    p *= scaleMod / r2;
    s *= scaleMod / r2;
  }

  float luma = length(p) / s;
  float ring = smoothstep(uGlow + 0.005, uGlow, abs(fract(luma * 10.0) - 0.5));
  
  vec3 neonCyan = vec3(0.0, 0.9, 1.0);
  vec3 neonGold = vec3(1.0, 0.8, 0.2);
  vec3 neonWhite = vec3(1.0);

  col += neonCyan * ring * (1.5 + audioMod * 2.0);
  col += neonGold * smoothstep(0.05, 0.0, luma) * 0.8;
  col += neonWhite * float(luma < 0.02);

  float finalLuma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, finalLuma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
