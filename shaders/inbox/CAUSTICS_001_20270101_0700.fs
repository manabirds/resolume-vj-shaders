/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Iterative trigonometric domain warping generates an intricate underwater caustic light network with sharp RGB color separation fringes.",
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
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float sc = uScale * (1.0 + 0.15 * audioKick);
  
  vec2 p = uv * sc;
  vec2 q = vec2(0.0);
  vec2 r = vec2(0.0);
  
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p += 0.2 * sin(p.yx * uWarp + vec2(t * 0.5, -t * 0.3) * fi);
    q = p + vec2(cos(t * 0.2 + fi), sin(t * 0.3 - fi));
    r += sin(q);
  }
  
  float d1 = abs(sin(r.x + r.y + t));
  float d2 = abs(cos(r.x - r.y - t));
  
  float cR = pow(1.0 / (d1 + 0.01), uGlow);
  float cG = pow(1.0 / (d2 + 0.01), uGlow);
  float cB = pow(1.0 / (abs(d1 - d2) + 0.01), uGlow * 0.9);
  
  vec3 col = vec3(cR, cG, cB) * 0.08;
  col += vec3(0.1, 0.4, 0.7) * (1.0 - length(uv));
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}
