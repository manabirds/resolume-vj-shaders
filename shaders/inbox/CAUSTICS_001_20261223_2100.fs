/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Optical caustics and crystal refraction pattern with chromatic dispersion for Layer 4.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uWarp",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec2 sampleCaustic(vec2 p, float t) {
    vec2 p2 = p;
    float flow = 0.0;
    float weight = 1.0;
    for (int i = 0; i < 3; i++) {
        p2 += cos(p2.yx * uWarp + vec2(t, -t)) * weight;
        flow += abs(dot(sin(p2), cos(p2.yx)));
        weight *= 0.5;
    }
    return vec2(flow, length(p2));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 p = uv * uScale;
  float audioBoost = shapeAudio(uAudioLow);

  vec2 cR = sampleCaustic(p + vec2(uDispersion), t);
  vec2 cG = sampleCaustic(p, t);
  vec2 cB = sampleCaustic(p - vec2(uDispersion), t);

  float intR = pow(1.0 / (cR.x + 0.05), uGlow);
  float intG = pow(1.0 / (cG.x + 0.05), uGlow);
  float intB = pow(1.0 / (cB.x + 0.05), uGlow);

  vec3 col = vec3(intR, intG, intB) * (0.2 + audioBoost * 1.5);
  col += vec3(0.1, 0.4, 0.8) * (1.0 / (cG.y + 0.5));

  gl_FragColor = vec4(col, 1.0);
}
