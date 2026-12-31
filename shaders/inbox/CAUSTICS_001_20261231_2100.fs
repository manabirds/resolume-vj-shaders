/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Iterative trigonometric domain warping generates intricate optical caustics with chromatic aberration and reciprocal falloff.",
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
    uv *= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    vec2 q = vec2(0.0);
    vec2 r = vec2(0.0);
    
    for (int i = 1; i < 4; i++) {
        float fi = float(i);
        q = vec2(
            cos(p.y * fi + t * 0.4 + q.x),
            sin(p.x * fi - t * 0.3 + q.y)
        );
        p += q * (uWarp / fi);
    }
    
    float causticR = 1.0 / (abs(sin(p.x + p.y + uDispersion) * cos(p.x - p.y)) + 0.02);
    float causticG = 1.0 / (abs(sin(p.x + p.y) * cos(p.x - p.y)) + 0.02);
    float causticB = 1.0 / (abs(sin(p.x + p.y - uDispersion) * cos(p.x - p.y)) + 0.02);
    
    vec3 col = vec3(causticR, causticG, causticB) * 0.15 * uGlow;
    col += vec3(0.1, 0.6, 1.0) * audio * 0.5;
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
