/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Flowing silk and opal marble textures twist through two stages of domain warping to create smooth, lustrous, high-gloss iridescent folds across the frame.",
  "INPUTS": [
    {
      "NAME": "speed",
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
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float res = mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
                  mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
  return res;
}

float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for (int i = 0; i < 4; i++) {
    f += w * noise(p);
    p *= 2.0;
    w *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * speed, 8.0);
  vec2 tCircle = vec2(cos(t * 0.5), sin(t * 0.5));

  vec2 q = vec2(fbm(uv + tCircle), fbm(uv + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(uv + uWarpDepth * q + tCircle * 0.5), fbm(uv + uWarpDepth * q + vec2(9.2, 2.8)));
  float f = fbm(uv + r);

  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (f * vec3(1.0, 1.1, 1.4) + vec3(0.0, 0.2, 0.4)));
  col *= (uSheen * f + 0.2);
  col /= (1.0 + col);

  gl_FragColor = vec4(col, 1.0);
}
