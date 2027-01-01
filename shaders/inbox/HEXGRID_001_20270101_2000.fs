/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A glowing hexagonal honeycomb grid lights up as concentric energy waves ripple outward from multiple nodes.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 18.0
    },
    {
      "NAME": "uEdgeWidth",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.01,
      "MAX": 0.12
    },
    {
      "NAME": "uWaveMode",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec2 st = uv * uScale;
  vec2 p = st;
  
  // Hexagon lattice approximation
  vec2 h = vec2(1.0, 1.73205);
  vec2 a = mod(p, h) - h * 0.5;
  vec2 b = mod(p - h * 0.5, h) - h * 0.5;
  vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
  
  float hexDist = max(dot(abs(gv), normalize(vec2(1.0, 1.73205))), abs(gv.x));
  float edge = smoothstep(uEdgeWidth, uEdgeWidth - 0.01, hexDist);
  
  float wave = sin(length(st) * 2.0 - t * 6.2831853 + mid * 3.0) * 0.5 + 0.5;
  
  vec3 hexColor = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.0, 0.8), wave);
  col = hexColor * edge * (0.6 + wave * 1.4);
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
