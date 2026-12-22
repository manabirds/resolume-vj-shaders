/*{
  "ISFVSN": "2.0",
  "CREDIT": "VJ Shader",
  "CATEGORIES": [
    "Crystal"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "density",
      "TYPE": "float",
      "DEFAULT": 5,
      "MIN": 2,
      "MAX": 15
    },
    {
      "NAME": "refractAmt",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0,
      "MAX": 0.2
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * density;
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  float m = 0.0;
  for(int y=-1; y<=1; y++) {
    for(int x=-1; x<=1; x++) {
      vec2 o = vec2(float(x), float(y));
      vec2 r = sin(ip + o + t) * 0.5 + 0.5;
      float d = length(fp - o - r);
      m += smoothstep(0.4, 0.0, d);
    }
  }
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.02, 0.05, 0.15) * m;
  col += vec3(0.1, 0.8, 1.0) * sin(m * 3.1415 + t + bass);
  col = clamp(col, 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
