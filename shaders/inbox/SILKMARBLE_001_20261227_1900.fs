/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "Flowing silk and opal marble textures emerge from two-stage domain warping that mimics shimmering liquid textile folds.",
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
  f += 0.5 * noise(p);
  p *= 2.0;
  f += 0.25 * noise(p);
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = uv * uScale;
  vec2 q = vec2(fbm(p + t), fbm(p + vec2(1.0)));
  vec2 r = vec2(fbm(p + uWarpDepth * q + vec2(t * 0.5)), fbm(p + q));
  float f = fbm(p + r);
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (vec3(0.2, 0.5, 0.8) * f + vec3(0.0, 0.33, 0.67)));
  
  col *= (1.0 + f * uSheen + audioBoost * 0.5);
  col = col / (col + vec3(1.0));
  
  gl_FragColor = vec4(col, 1.0);
}
