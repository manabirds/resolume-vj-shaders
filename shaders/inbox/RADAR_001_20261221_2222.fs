/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar radar sweep with concentric range rings and target blips on pitch-black background for LED overlay.",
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
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main(void) {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  if (theta < 0.0) theta += TWO_PI;

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  float rot = t;

  vec3 col = vec3(0.0);
  float audioBoost = shapeAudio(uAudioHigh);

  // Concentric range rings
  float rings = abs(sin(r * uRings * 3.14159));
  rings = smoothstep(0.9, 1.0, rings);
  col += vec3(0.0, 0.4, 0.5) * rings * (0.5 + 0.5 * audioBoost);

  // Crosshairs
  float crosshair = smoothstep(0.003, 0.0, abs(uv.x)) + smoothstep(0.003, 0.0, abs(uv.y));
  col += vec3(0.0, 0.6, 0.7) * crosshair * 0.4;

  // Sweep beam with afterglow
  float diff = mod(theta - rot, TWO_PI);
  float sweep = exp(-uSweepFade * diff);
  col += vec3(0.0, 0.9, 1.0) * sweep;

  // Blips
  for (int i = 0; i < 8; i++) {
    if (float(i) < uBlipCount) {
      float angleSeed = float(i) * 1.35;
      float distSeed = 0.2 + 0.6 * fract(sin(float(i) * 43.12) * 437.1);
      vec2 blipPos = vec2(cos(angleSeed), sin(angleSeed)) * distSeed;
      float dBlip = length(uv - blipPos);
      float blipGlow = smoothstep(0.03, 0.0, dBlip);
      
      float sweepDelta = abs(mod(angleSeed - rot, TWO_PI));
      float flash = step(sweepDelta, 0.2) * (1.0 + 3.0 * audioBoost);
      col += vec3(1.0, 1.0, 1.0) * blipGlow * flash;
    }
  }

  // Edge bounds
  float outerMask = smoothstep(0.9, 0.85, r);
  col *= outerMask;

  // Black floor clipping
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
