/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A hyperbolic Poincaré disc {3,8} tiling is generated via bounded circle inversions enclosed by a glowing golden rim.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  uv *= uScale;
  float r = length(uv);
  
  // Golden rim boundary
  float rim = smoothstep(0.98, 0.99, r) - smoothstep(0.99, 1.0, r);
  
  vec2 p = uv;
  int inversions = 0;
  for (int i = 0; i < 6; i++) {
    if (length(p) > 1.0) {
      p = invertCircle(p, vec2(0.0), 1.0);
      inversions++;
    }
  }
  
  float pat = sin(p.x * 10.0 + t) * cos(p.y * 10.0 - t);
  vec3 col = vec3(0.1, 0.4, 0.9) * abs(pat);
  col += vec3(0.9, 0.7, 0.1) * rim * uGlow * 2.0;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
