/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Interlocking optical caustic webs shimmer seamlessly across the full canvas, concentrating bright reciprocal-falloff light ridges fringed with delicate shifted chromatic refraction halos.",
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
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

float causticWave(vec2 p, float t) {
    vec2 q = p;
    for (int i = 0; i < 3; i++) {
        q += sin(q.yx * 2.0 + t) * 0.5;
    }
    return abs(sin(q.x + q.y));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = 1.0 + 0.4 * shapeAudio(uAudioLow);
    
    vec2 p = uv * uScale;
    float dR = causticWave(p + vec2(uDispersion, 0.0), t * audioBoost);
    float dG = causticWave(p, t * audioBoost);
    float dB = causticWave(p - vec2(uDispersion, 0.0), t * audioBoost);
    
    vec3 col = vec3(
        pow(1.0 / (dR + 0.05), uGlow * 0.5),
        pow(1.0 / (dG + 0.05), uGlow * 0.5),
        pow(1.0 / (dB + 0.05), uGlow * 0.5)
    );
    
    col *= 0.15;
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
