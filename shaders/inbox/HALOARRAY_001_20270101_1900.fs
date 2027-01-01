/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A vertical array of motorized LED rings articulates glowing wave segments around a stable center. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uTiltAmp",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSegCount",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 32.0
    },
    {
      "NAME": "uChaseSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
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
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.0);
  const int NUM_RINGS = 7;
  for (int i = 0; i < NUM_RINGS; ++i) {
    float fi = float(i) - 3.0;
    float yOffset = fi * 0.12 + sin(t + fi * 0.5) * uTiltAmp * 0.05;
    vec2 ringUv = uv - vec2(0.0, yOffset);
    ringUv.y /= (0.25 + 0.1 * abs(fi));

    float r = length(ringUv);
    float theta = atan(ringUv.y, ringUv.x);
    float segId = floor((theta / 6.2831853 + 0.5) * uSegCount);
    float segHash = fract(sin(segId * 12.9898 + fi) * 43758.5453);
    float chase = step(0.6, fract(segHash + t * uChaseSpeed * 0.25 + audioKick * 0.5));

    float ringDist = abs(r - (0.35 + audioKick * 0.1));
    float ringGlow = uGlow / (ringDist * 180.0 + 0.01) * chase;

    vec3 ringColor = mix(vec3(0.7, 0.8, 1.0), vec3(0.1, 0.6, 1.0), abs(fi) / 3.0);
    col += ringColor * ringGlow * (1.0 - abs(fi) * 0.12);
  }

  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col * luma, alpha);
}
