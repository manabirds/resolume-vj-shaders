/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vast clouds of amethyst and turquoise ionized gas billow across the frame, punctuated by dense clusters of microscopic stardust.",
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
      "DEFAULT": 2.2,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uStarfield",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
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
#ifdef GL_ES
precision mediump float;
#endif

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash(i);
  float b = hash(i + vec2(1.0, 0.0));
  float c = hash(i + vec2(0.0, 1.0));
  float d = hash(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(cos(0.5), sin(0.5), -sin(0.5), cos(0.5));
  for (int i = 0; i < 4; i++) {
    v += a * noise(p);
    p = rot * p * 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale + vec2(t * 0.1, t * 0.05);
  float n = fbm(p);
  float filaments = pow(1.0 - abs(n * 2.0 - 1.0), 3.0) * uDensity;
  
  float stars = step(0.97, hash(uv * 200.0 + t)) * uStarfield;
  
  vec3 col = mix(vec3(0.05, 0.02, 0.15), vec3(0.2, 0.05, 0.4), n);
  col += vec3(0.0, 0.6, 0.8) * filaments * (1.0 + audio * 1.5);
  col += vec3(1.0, 0.9, 0.8) * stars;
  
  gl_FragColor = vec4(col, 1.0);
}
