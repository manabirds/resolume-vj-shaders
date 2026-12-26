/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sharp faceted crystal structures fill the frame, refracting ambient light into brilliant chromatic diamond sparkles that glitter across hard planar edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec2 n = floor(p);
  vec2 f = fract(p) - 0.5;
  
  float minDist = 1.0;
  vec2 cellId = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.4 * sin(t + 6.28318 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < minDist) {
        minDist = d;
        cellId = n + g;
      }
    }
  }
  
  float facet = abs(sin(cellId.x * 2.3 + cellId.y * 3.7 + t));
  float sparkle = pow(facet, 6.0) * uSparkle * (1.0 + audio * 2.0);
  
  vec3 col = vec3(0.0);
  vec3 cDeep = vec3(0.05, 0.1, 0.3);
  vec3 cCyan = vec3(0.0, 0.85, 1.0);
  vec3 cMagenta = vec3(1.0, 0.2, 0.8);
  
  col += mix(cDeep, cCyan, facet);
  col += cMagenta * sparkle;
  col += vec3(1.0) * sparkle * 1.5;
  
  col *= smoothstep(0.8, 0.2, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
