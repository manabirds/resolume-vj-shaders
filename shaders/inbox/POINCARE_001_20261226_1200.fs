/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] A hyperbolic Poincare disc tiling generates infinite repeating geometric cells via bounded circle inversions, bordered by a glowing golden rim.",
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

vec2 invertCircle(vec2 p, vec2 center, float radius) {
  vec2 d = p - center;
  float r2 = max(dot(d, d), 1e-5);
  return center + d * (radius * radius / r2);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  float r = length(p);
  
  vec3 col = vec3(0.0);
  float invCount = 0.0;
  
  if (r < 0.995) {
    vec2 cp = p;
    for (int i = 0; i < 6; i++) {
      float angle = float(i) * 1.04719755 + t * 0.2;
      vec2 center = vec2(cos(angle), sin(angle)) * 0.6;
      if (length(cp - center) < 0.6) {
        cp = invertCircle(cp, center, 0.5);
        invCount += 1.0;
      }
    }
    
    float pat = sin(cp.x * 10.0) * cos(cp.y * 10.0);
    vec3 baseCol = 0.5 + 0.5 * cos(invCount * uHueStep + vec3(0.0, 2.0, 4.0));
    col = baseCol * abs(pat) * uGlow;
  }
  
  float rim = smoothstep(0.97, 0.99, r) - smoothstep(0.99, 1.01, r);
  col += vec3(1.0, 0.8, 0.3) * rim * 2.0;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
