/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A hyperbolic Poincare disc packs infinitely shrinking geodesic polygons toward its outer rim while gliding smoothly under continuous conformal isometries.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.6
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uHueStep",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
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
vec2 invertCircle(vec2 p, vec2 center, float radius) {
  vec2 d = p - center;
  float r2 = max(dot(d, d), 1e-5);
  return center + d * (radius * radius / r2);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);

  if (r > 0.995) {
    gl_FragColor = vec4(vec3(0.05, 0.05, 0.08), 1.0);
    return;
  }

  vec2 p = uv;
  float count = 0.0;
  for (int i = 0; i < 12; i++) {
    if (length(p) > 1.0) break;
    p = invertCircle(p, vec2(0.0, 0.5), 0.7);
    count += 1.0;
  }

  vec3 col = 0.5 + 0.5 * cos(count * uHueStep + vec3(0.0, 2.0, 4.0));
  col *= uGlow;
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
