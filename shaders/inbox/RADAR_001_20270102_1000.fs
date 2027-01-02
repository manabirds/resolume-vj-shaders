/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A crisp polar radar sweep arm rotates smoothly over sparse concentric range rings and delicate degree ticks on pure black, momentarily waking glowing target echo blips that dissolve gently into trailing darkness.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uSweepFade", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uBlipCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 0.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = mod(atan(uv.y, uv.x) + TWO_PI, TWO_PI);

  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float kickHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float sweepAngle = mod(t * 1.5, TWO_PI);

  vec3 col = vec3(0.0);
  float scopeRadius = 0.48;

  if (r < scopeRadius) {
    // Concentric range rings
    float ringFrac = fract(r * (uRings / scopeRadius));
    float ringDist = abs(ringFrac - 0.5);
    float ringLine = smoothstep(0.03, 0.0, abs(ringDist - 0.5));

    // Fine degree ticks on azimuth
    float tick = abs(sin(theta * 36.0));
    float tickMark = smoothstep(0.96, 1.0, tick) * smoothstep(0.01, 0.0, abs(r - scopeRadius * 0.9));

    // Crosshair axes
    float crosshair = min(smoothstep(0.002, 0.0, abs(uv.x)), smoothstep(0.002, 0.0, abs(uv.y)));

    // Sweep beam & exponential phosphor fade
    float deltaAngle = mod(sweepAngle - theta + TWO_PI, TWO_PI);
    float sweepTrail = exp(-uSweepFade * deltaAngle);
    float sweepBeam = smoothstep(0.03, 0.0, deltaAngle);

    vec3 scopeCyan = vec3(0.0, 0.9, 1.0);
    col += scopeCyan * (ringLine * 0.25 + tickMark * 0.4 + crosshair * 0.3);
    col += (scopeCyan * sweepTrail * 0.5 + vec3(0.7, 0.95, 1.0) * sweepBeam * 1.2);

    // Target blips
    for (int i = 0; i < 8; i++) {
      if (float(i) >= uBlipCount) continue;
      float fi = float(i) + 1.0;
      float blipR = 0.12 + 0.32 * hash11(fi * 3.71);
      float blipA = hash11(fi * 9.17) * TWO_PI;
      vec2 blipPos = vec2(cos(blipA), sin(blipA)) * blipR;

      float dBlip = length(uv - blipPos);
      float blipDelta = mod(sweepAngle - blipA + TWO_PI, TWO_PI);
      float wake = exp(-uSweepFade * 0.7 * blipDelta) * (1.0 + 2.0 * kickHigh);
      float blipDot = smoothstep(0.012, 0.0, dBlip) * wake;

      col += vec3(1.0, 1.0, 1.0) * blipDot * 1.8;
    }
  }

  // Scope perimeter border
  float border = abs(r - scopeRadius);
  col += vec3(0.0, 0.9, 1.0) * smoothstep(0.004, 0.0, border);

  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
