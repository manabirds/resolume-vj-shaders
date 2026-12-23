/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings and target blips on a pure pitch-black background.",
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
#define TWO_PI 6.2831853

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= 2.5;
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;

  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  if (theta < 0.0) theta += TWO_PI;

  float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  // Sweep beam
  float sweepAngle = mod(t * 2.0, TWO_PI);
  float diff = mod(sweepAngle - theta, TWO_PI);
  float sweep = exp(-uSweepFade * diff);

  // Rings
  float rings = smoothstep(0.04, 0.0, abs(fract(r * uRings) - 0.5));
  
  // Blips
  float blips = 0.0;
  for (int i = 0; i < 8; i++) {
    if (float(i) < uBlipCount) {
      float angleOffset = float(i) * 0.8 + 1.2;
      float distOffset = 0.3 + mod(float(i) * 0.3, 1.5);
      vec2 blipPos = vec2(cos(angleOffset), sin(angleOffset)) * distOffset;
      float bDist = length(uv - blipPos);
      float activeFlash = step(abs(diff - 0.2), 0.3);
      blips += smoothstep(0.05, 0.0, bDist) * (0.5 + activeFlash * (1.5 + audioHigh * 3.0));
    }
  }

  vec3 col = vec3(0.0);
  vec3 cyan = vec3(0.0, 0.9, 1.0);
  vec3 white = vec3(1.0);

  col += cyan * rings * 0.6;
  col += cyan * sweep * 1.5;
  col += white * blips;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
