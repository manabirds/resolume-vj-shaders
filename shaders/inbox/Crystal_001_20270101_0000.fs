/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Polygon cell gradients act as crystal facet normals, computing sharp RGB chromatic dispersion, caustic light rays, and glittering specular highlights.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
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
vec2 voronoiHash(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  p *= (1.0 + audioL * 0.15);
  
  vec2 n = floor(p);
  vec2 f = fract(p);
  
  float minDist = 8.0;
  vec2 mPoint = vec2(0.0);
  for(int j=-1; j<=1; j++) {
    for(int i=-1; i<=1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = voronoiHash(n + g);
      o = 0.5 + 0.5 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if(d < minDist) {
        minDist = d;
        mPoint = r;
      }
    }
  }
  
  float edge = smoothstep(0.0, 0.1, abs(minDist));
  float caustic = pow(1.0 - sqrt(minDist), 3.0) * uGlow;
  
  vec3 col = vec3(0.0);
  col.r += sin(caustic * 3.1415 + uDispersion) * 0.5 + 0.5;
  col.g += sin(caustic * 3.1415) * 0.5 + 0.5;
  col.b += sin(caustic * 3.1415 - uDispersion) * 0.5 + 0.5;
  
  col *= (1.0 - edge * 0.7);
  col += vec3(1.0) * pow(max(1.0 - length(uv) * 1.5, 0.0), 4.0) * (1.0 + audioL);
  
  gl_FragColor = vec4(col, 1.0);
}
