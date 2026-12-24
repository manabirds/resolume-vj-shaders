/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical caustics and crystal refraction pattern with chromatic dispersion.",
  "TYPE": "SOURCE",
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

float causticPattern(vec2 p, float t) {
    vec2 q = p;
    for (int i = 0; i < 3; i++) {
        q += sin(q.yx * uWarp + t + float(i));
    }
    float val = abs(sin(q.x + q.y));
    return pow(1.0 / (val + 0.05), uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec2 p = uv * uScale;
    float kick = shapeAudio(uAudioLow);
    
    float r = causticPattern(p - vec2(uDispersion, 0.0), t + kick);
    float g = causticPattern(p, t + kick);
    float b = causticPattern(p + vec2(uDispersion, 0.0), t + kick);
    
    vec3 col = vec3(r, g, b) * 0.15;
    col = col / (col + vec3(1.0));
    
    gl_FragColor = vec4(col, 1.0);
}
