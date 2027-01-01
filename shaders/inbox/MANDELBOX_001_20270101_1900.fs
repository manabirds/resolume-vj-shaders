/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A complex folding Mandelbox fractal interior stretches infinitely with glowing geometric edge traps. [Layer4 / Main Visual]",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.35,
      "MIN": 1.6,
      "MAX": 3.1
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uOrbitTint",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 2.0) * uAudioGain;

  vec3 ro = vec3(sin(t) * 0.5, cos(t) * 0.5, t * 0.5);
  vec3 rd = normalize(vec3(uv, 1.0 - length(uv) * 0.3));

  float d = 0.0;
  float minRad = 10.0;
  vec3 p = ro;

  for (int i = 0; i < 35; ++i) {
    p = ro + rd * d;
    // Mandelbox KIFS approximation
    p = clamp(p, -1.0, 1.0) * 2.0 - p;
    float r2 = dot(p, p);
    if (r2 < 0.5) p *= (1.0 / 0.5);
    else if (r2 < 1.0) p *= (1.0 / r2);
    p = p * uScale + ro;
    
    float dist = length(p) * 0.2;
    minRad = min(minRad, length(p));
    d += dist * 0.72;
    if (d > 10.0) break;
  }

  vec3 col = mix(vec3(0.0, 0.4, 0.8), vec3(0.8, 0.1, 0.7), minRad * uOrbitTint);
  col += vec3(1.0, 0.8, 0.3) * (1.0 / (minRad + 0.1)) * uGlow * (0.5 + bass * 0.5);
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
