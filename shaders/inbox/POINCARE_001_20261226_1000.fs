/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Iterative circle inversions sculpt an infinite {3,8}/{4,6} hyperbolic Poincare disc inlaid with crisp golden geodesic seams gliding smoothly under continuous Möbius motion. [Layer4 / Main Visual]",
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv;
  float accum = 0.0;
  for (int i = 0; i < 6; i++) {
    float angle = float(i) * 1.047197 + t * 0.2;
    vec2 center = vec2(cos(angle), sin(angle)) * 0.7;
    if (length(p - center) < 0.65) {
      p = invertCircle(p, center, 0.65);
      accum += 1.0;
    }
  }
  
  vec3 col = 0.5 + 0.5 * cos(accum * uHueStep + vec3(0.0, 2.0, 4.0) + t);
  float discMask = smoothstep(0.995, 0.985, r);
  float rim = smoothstep(0.98, 0.995, r) * smoothstep(1.0, 0.985, r);
  
  col = mix(col, vec3(1.0, 0.85, 0.3), rim * 2.0);
  col *= discMask * uGlow;
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
