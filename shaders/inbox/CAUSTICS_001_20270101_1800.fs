/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Interlaced web-like light caustics ripple across fractured crystalline planes with intense spectral dispersion.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    for (int i = 1; i < 4; i++) {
        float fi = float(i);
        p += vec2(cos(p.y * fi + t), sin(p.x * fi - t)) * (uWarp / fi);
    }
    float d = abs(sin(p.x + cos(p.y)) - cos(p.y - sin(p.x)));
    float audioFactor = 1.0 + shapeAudio(uAudioLow) * 1.5;
    float cR = pow(1.0 / (abs(d - uDispersion) + 0.02), uGlow) * audioFactor;
    float cG = pow(1.0 / (abs(d) + 0.02), uGlow) * audioFactor;
    float cB = pow(1.0 / (abs(d + uDispersion) + 0.02), uGlow) * audioFactor;
    vec3 col = vec3(cR, cG, cB) * 0.12;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
