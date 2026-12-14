/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec2 hash22(vec2 p) {
  p = fract(p * vec2(234.34, 435.345));
  p += dot(p, p + 34.23);
  return fract(vec2(p.x * p.y, p.x + p.y));
}

vec3 voronoi(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float mDist = 8.0;
  vec2 mDiff = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 diff = g + o - f;
      float d = dot(diff, diff);
      if (d < mDist) {
        mDist = d;
        mDiff = diff;
      }
    }
  }
  return vec3(sqrt(mDist), mDiff);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  float r = length(uv);
  
  vec3 vR = voronoi(uv * facetDensity + vec2(dispersion, 0.0), t);
  vec3 vG = voronoi(uv * facetDensity, t);
  vec3 vB = voronoi(uv * facetDensity - vec2(dispersion, 0.0), t);

  vec3 norm = normalize(vec3(vG.yz, 0.35));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  spec += pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 8.0) * 0.5;
  spec *= (1.0 + 1.2 * audioHigh);

  float edge = smoothstep(0.02, 0.08, abs(vG.x - 0.5));
  vec3 col = vec3(vR.x, vG.x, vB.x) * gemColor.rgb * 0.6;
  col += vec3(1.0, 0.95, 0.9) * spec * sparkleGlow;
  col += gemColor.rgb * (1.0 - edge) * 0.7;
  col *= smoothstep(0.9, 0.1, r);

  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
