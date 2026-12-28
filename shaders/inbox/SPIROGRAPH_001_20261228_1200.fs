/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate multi-lobed epitrochoid curve with thin-film rainbow iridescence rotates gently around an untouched center logo area.",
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
  float rad = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  if (rad > uCenterGap) {
    float curve = sin(theta * uHarmonicRatio + t) * 0.15 + 0.4;
    float d = abs(rad - curve);
    float line = smoothstep(0.04, 0.0, d);
    vec3 irrd = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.3, 0.6) + rad * 3.0 + t));
    col += irrd * line * uGlow * (1.0 + uAudioGain);
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
