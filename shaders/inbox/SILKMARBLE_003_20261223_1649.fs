/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Single-pass two-stage domain warping filling the full frame with flowing silk and opal marble textures.",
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
float noise(vec2 p) {
  return sin(p.x * 10.0) * cos(p.y * 10.0);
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
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));

  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv;
  vec2 q = vec2(fbm(p + tCircle * 0.2), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + tCircle), fbm(p + q + tCircle * 0.5));
  float f = fbm(p + r);

  vec3 col = vec3(0.1, 0.05, 0.2);
  vec3 indigo = vec3(0.05, 0.1, 0.3);
  vec3 violet = vec3(0.4, 0.1, 0.5);
  vec3 cyan = vec3(0.0, 0.8, 0.9);
  vec3 pearlRose = vec3(0.9, 0.6, 0.8);

  col = mix(indigo, violet, clamp(f * f * 4.0, 0.0, 1.0));
  col = mix(col, cyan, clamp(length(q), 0.0, 1.0));
  col = mix(col, pearlRose, clamp(length(r), 0.0, 1.0));

  float sheen = pow(abs(f), 2.0) * uSheen * (1.0 + audioMod * 2.0);
  col += vec3(sheen);

  col = col / (col + vec3(1.0));

  gl_FragColor = vec4(col, 1.0);
}
