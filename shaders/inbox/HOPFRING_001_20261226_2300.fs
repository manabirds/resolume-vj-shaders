/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A single-pass 4D stereographic projection maps linked great circles into a luminous floating torus halo around a dark circular void.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.38,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.88,
      "MIN": 0.0,
      "MAX": 1.5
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return pow(clamp(max(rawFft, idleLfo), 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= uScale;
  float r = length(uv);
  float th = atan(uv.y, uv.x);

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = shapedFft(audioBass * uAudioGain, TIME, 0.5);
  float med = shapedFft(audioMed * uAudioGain, TIME, 1.0);
  float high = shapedFft(audioHigh * uAudioGain, TIME, 2.0);

  vec3 col = vec3(0.0);
  const int RINGS = 14;
  for (int i = 0; i < RINGS; i++) {
    float fi = float(i) / float(RINGS);
    float phase = t + fi * 6.2831853;
    float ringR = uCenterGap + 0.12 * float(i) + 0.04 * bass * sin(phase);
    float dist = abs(r - ringR);
    float width = 0.005 + 0.003 * high;
    float edge = smoothstep(width, 0.0, dist) * uGlow;
    
    vec3 ringCol = 0.5 + 0.5 * cos(6.2831853 * (fi + vec3(0.0, 0.33, 0.67) + med * 0.2));
    col += ringCol * edge;
  }

  // Center safety gap
  float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.02, r);
  col *= safeMask;

  col = acesApprox(col);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) * safeMask;

  gl_FragColor = vec4(col, alpha);
}
