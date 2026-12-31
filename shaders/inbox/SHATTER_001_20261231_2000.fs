/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial impact glass fracture veins glow strictly along crisp cell borders while leaving sharp shards completely dark and transparent.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 7.5,
      "MIN": 3.0,
      "MAX": 16.0
    },
    {
      "NAME": "uCrackWidth",
      "TYPE": "float",
      "DEFAULT": 0.035,
      "MIN": 0.01,
      "MAX": 0.09
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
float voronoiEdge(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.42 * sin(t + 6.2831853 * o);
      float d = length(g + o - f);
      if (d < d1) {
        d2 = d1;
        d1 = d;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audioBoost = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  float edge = voronoiEdge(p, t);
  
  float crack = smoothstep(uCrackWidth, 0.0, edge) * uGlow;
  
  vec3 col = vec3(0.0);
  col += vec3(0.2, 0.75, 0.97) * crack * (1.0 + audioBoost * 1.5);
  col += vec3(1.0, 1.0, 1.0) * smoothstep(uCrackWidth * 0.3, 0.0, edge) * 1.2;
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
