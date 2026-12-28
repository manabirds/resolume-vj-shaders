/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "Shimmering folds of liquid opalescent textile ripple across the frame through double-nested domain warping equations.",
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
  return sin(p.x) * cos(p.y);
}

float fbm(vec2 p) {
  float f = 0.0;
  float amp = 0.5;
  for (int i = 0; i < 3; i++) {
    f += amp * noise(p);
    p *= 2.0;
    amp *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 tCircle = vec2(cos(TIME * uSpeed * 0.5), sin(TIME * uSpeed * 0.5));
  vec2 p = uv * uScale + tCircle;
  
  vec2 q = vec2(fbm(p), fbm(p + vec2(5.2, 1.3)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + tCircle), fbm(p + q));
  float f = fbm(p + r);
  
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + f * vec3(1.0, 1.0, 1.0) + length(q) * 0.2));
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  col += vec3(r.x * uSheen * 0.3) + audioBoost * 0.2;
  
  gl_FragColor = vec4(col, 1.0);
}
