/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A rotating green radar sweep beam illuminates concentric distance rings and fading target blips on a dark tactical grid.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uRings",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uSweepFade",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uBlipCount",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 0.0,
      "MAX": 8.0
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float ring = abs(fract(r * uRings - 0.5) - 0.5) / fwidth(r * uRings);
  float ringLine = smoothstep(0.8, 0.0, ring);
  
  float sweepAngle = mod(theta - t, 6.28318);
  float sweep = exp(-uSweepFade * sweepAngle);
  
  col += vec3(0.0, 1.0, 0.4) * (ringLine * 0.3 + sweep * 0.8);
  
  const int MAX_BLIPS = 8;
  for (int i = 0; i < MAX_BLIPS; i++) {
    if (float(i) < uBlipCount) {
      float h1 = fract(sin(float(i) * 54.32) * 43758.5453);
      float h2 = fract(cos(float(i) * 12.34) * 23456.7891);
      vec2 blipPos = vec2(sin(h1 * 6.28), cos(h2 * 6.28)) * 0.3;
      float d = length(uv - blipPos);
      float blip = smoothstep(0.03, 0.0, d) * (1.0 + audioBoost * 2.0);
      col += vec3(0.8, 1.0, 0.9) * blip;
    }
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
