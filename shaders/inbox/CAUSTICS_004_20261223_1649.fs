/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Single-pass optical caustics and crystal refraction pattern with chromatic dispersion.",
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
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 p = uv * uScale;
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 pR = p + vec2(uDispersion, 0.0);
    vec2 pG = p;
    vec2 pB = p - vec2(uDispersion, 0.0);
    
    for (int i = 0; i < 3; i++) {
        float fi = float(i + 1);
        pR += cos(pR.yx * fi + t) / fi * uWarp;
        pG += cos(pG.yx * fi + t) / fi * uWarp;
        pB += cos(pB.yx * fi + t) / fi * uWarp;
    }
    
    float dR = abs(sin(pR.x + pR.y));
    float dG = abs(sin(pG.x + pG.y));
    float dB = abs(sin(pB.x + pB.y));
    
    float cR = pow(1.0 / (dR + 0.05), uGlow);
    float cG = pow(1.0 / (dG + 0.05), uGlow);
    float cB = pow(1.0 / (dB + 0.05), uGlow);
    
    vec3 col = vec3(cR, cG, cB) * 0.2 * (1.0 + audioL * 2.0);
    
    gl_FragColor = vec4(col, 1.0);
}
