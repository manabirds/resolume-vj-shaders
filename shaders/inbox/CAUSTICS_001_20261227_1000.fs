/*{
  "ISFVSN": "2.0",
  "TYPE": "FESTIVAL_SOURCE",
  "DESCRIPTION": "Multi-octave trigonometric wave lattices warp into blazing submerged crystal caustics, dispersing sharp reciprocal light intersections into vivid spatially separated red, green, and blue fringes.",
  "INPUTS": [
    {
      "NAME": "speed",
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
    },
    {
      "NAME": "hueShift",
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

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float computeCaustic(vec2 uv, float t) {
  vec2 p = uv;
  for(int i = 1; i < 4; i++) {
    float fi = float(i);
    p += vec2(sin(p.y * fi + t), cos(p.x * fi - t)) / fi * uWarp;
  }
  float d = abs(sin(p.x + p.y) + cos(p.x - p.y));
  return pow(1.0 / (d + 0.05), uGlow * 0.7);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed * 0.125, 1.0);
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  float kick = shapeAudio(uAudioLow);
  
  float cR = computeCaustic(p + vec2(uDispersion + kick * 0.02, 0.0), t);
  float cG = computeCaustic(p, t);
  float cB = computeCaustic(p - vec2(uDispersion + kick * 0.02, 0.0), t);
  
  vec3 col = vec3(cR, cG, cB) * 0.35;
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
