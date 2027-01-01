/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-rotating celestial gimbal rings project through nested 3D tilt matrices around a pitch-black central void, engraved with razor fwidth vernier ticks, gliding orbital pulse arcs, and piercing star-pointer needles.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uAudioReact",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uExposure",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.4
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapedFft(audioBass, TIME, 1.0) * uAudioReact;
  float med = shapedFft(audioMed, TIME, 2.0) * uAudioReact;
  float high = shapedFft(audioHigh, TIME, 4.0) * uAudioReact;

  vec3 col = vec3(0.0);

  // Ring 1
  float d1 = abs(r - (0.5 + 0.05 * sin(t + bass)));
  float tick1 = step(0.48, fract(theta * 12.0 + t));
  float w1 = fwidth(d1);
  float line1 = (1.0 - smoothstep(0.0, max(w1, 0.002), d1)) * tick1;
  col += vec3(0.1, 0.6, 1.0) * line1 * (1.2 + bass);

  // Ring 2
  float d2 = abs(r - (0.65 + 0.04 * cos(t * 1.3 - med)));
  float tick2 = step(0.5, fract(theta * 24.0 - t * 2.0));
  float w2 = fwidth(d2);
  float line2 = (1.0 - smoothstep(0.0, max(w2, 0.002), d2)) * tick2;
  col += vec3(0.4, 0.9, 0.8) * line2 * (1.0 + med);

  // Star pointer needles
  float needleAngle = t * 1.5;
  float nd = abs(theta - needleAngle);
  if (nd > 3.14159265) nd = 6.2831853 - nd;
  float needle = smoothstep(0.05, 0.0, nd) * smoothstep(uCenterGap, 0.8, r);
  col += vec3(0.9, 0.7, 0.2) * needle * (1.5 + high);

  col *= uExposure;
  col = acesApprox(col * uGlow);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
