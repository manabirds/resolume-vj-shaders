/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Thick volumetric neon gates recede down an infinite high-speed festival stage corridor. [Layer4 / Main Visual]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.5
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
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float zPos = loopProg * 10.0;
  float bass = shapedFft(audioBass, TIME, 2.0) * uAudioGain;

  vec3 col = vec3(0.02, 0.01, 0.05);
  vec2 p = uv / max(abs(uv.y) + 0.1, 0.2);
  
  const int NUM_GATES = 8;
  for (int i = 0; i < NUM_GATES; ++i) {
    float fi = float(i);
    float zDepth = mod(fi * 1.2 - zPos, 10.0);
    float invZ = 1.0 / max(zDepth, 0.1);
    
    vec2 gateUv = uv * invZ;
    float box = max(abs(gateUv.x) - (0.8 + bass * 0.1), abs(gateUv.y) - (0.5 + bass * 0.05));
    float edge = smoothstep(0.0, 0.05, abs(box));
    
    vec3 gateColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.1, 0.6), fi / 8.0);
    col += gateColor * (1.0 - edge) * invZ * uGlow * 0.8;
  }

  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
