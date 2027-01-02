/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Shimmering folds of liquid opal and pearl silk ripple across the screen with iridescent pearlescent reflections.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uWarpDepth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 3.5
    },
    {
      "NAME": "uSheen",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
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
#ifdef GL_ES
precision mediump float;
#endif

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
             mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 3; i++) {
    v += a * noise(p);
    p *= 2.0;
    a *= 0.5;
  }
  return v;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 tCircle = vec2(cos(TIME * uSpeed * 0.5), sin(TIME * uSpeed * 0.5));
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + tCircle), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + tCircle * 0.5), fbm(p + uWarpDepth * q + vec2(1.7, 9.2)));
  float f = fbm(p + r);
  
  vec3 col = mix(vec3(0.05, 0.08, 0.2), vec3(0.8, 0.4, 0.6), f);
  col += vec3(0.2, 0.6, 0.8) * length(q) * uSheen;
  col += vec3(1.0, 1.0, 1.0) * pow(f, 4.0) * (1.0 + audio);
  
  gl_FragColor = vec4(col, 1.0);
}
