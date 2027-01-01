/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A glowing radar sweep beam rotates across concentric range rings while leaving fading target blips. [Layer3 / Blend: Add or Screen]",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float audioVal = shapeAudio(uAudioHigh);

  float r = length(uv);
  float theta = atan(uv.y, uv.x) + 3.14159265;

  float rings = abs(fract(r * uRings - 0.5) - 0.5) / uRings;
  float ringLine = smoothstep(0.01, 0.0, rings);

  float sweepAngle = mod(t, 6.2831853);
  float sweepDiff = mod(theta - sweepAngle, 6.2831853);
  float sweep = exp(-uSweepFade * sweepDiff);

  vec3 col = vec3(0.0, 0.8, 0.5) * (ringLine + sweep * (1.0 + audioVal * 2.0));
  col = acesApprox(col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * luma, alpha);
}
