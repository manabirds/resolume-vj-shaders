/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet Refraction",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "gemTone", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, vec2 cT) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for(int j=-1; j<=1; ++j) {
    for(int i=-1; i<=1; ++i) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 offset = 0.5 + 0.4 * sin(cT + 6.2831853 * o);
      vec2 r = g + offset - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), normalize(mr));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 cLoop = vec2(cos(loopT), sin(loopT));

  vec2 p = uv * facetDensity;
  vec3 v = voronoiFacets(p, cLoop);
  vec3 norm = normalize(vec3(v.yz * 0.8, 0.6));

  // Chromatic dispersion (RGB refraction split)
  vec3 col = vec3(0.0);
  for(int i=0; i<3; ++i) {
    float offset = (float(i) - 1.0) * dispersion;
    vec3 refrNorm = normalize(norm + vec3(offset, -offset, 0.0));
    float refrPattern = sin(dot(refrNorm.xy, uv * 8.0) * 4.0 + loopT * 2.0);
    col[i] = smoothstep(-0.2, 0.9, refrPattern);
  }

  // Facet border caustic gleam
  float edge = smoothstep(0.04, 0.0, abs(v.x - 0.5));
  vec3 lightDir = normalize(vec3(cLoop.x, cLoop.y, 0.7));
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  float sparkle = pow(max(sin(dot(uv, vec2(15.0, 25.0)) + loopT * 6.0), 0.0), 16.0) * sparkleIntensity;

  // Gem tone tint
  vec3 gemCol = 0.55 + 0.45 * cos(6.2831853 * (gemTone + hueShift + vec3(0.0, 0.33, 0.67)));
  vec3 finalCol = col * gemCol * 0.9 + edge * vec3(0.6, 0.8, 1.0) * 0.7 + vec3(spec + sparkle) * (1.0 + 0.5 * audioHigh);
  finalCol *= smoothstep(1.3, 0.2, length(uv));

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
