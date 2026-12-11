/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Diamond Crystal Facet Caustic Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 voronoi(vec2 p, vec2 tC) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float mDist = 8.0;
  vec2 mPoint = vec2(0.0);
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(n + g + tC) * 0.5 + 0.5;
      vec2 delta = g + o - f;
      float d = dot(delta, delta);
      if (d < mDist) {
        mDist = d;
        mPoint = delta;
      }
    }
  }
  return vec2(sqrt(mDist), length(mPoint));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  vec2 tC = vec2(cos(t), sin(t)) * 1.5;

  vec2 p = uv * facetDensity;
  float split = chromaSplit * (1.0 + audioHigh * 0.8);

  float vR = voronoi(p - vec2(split, 0.0), tC).x;
  float vG = voronoi(p, tC).x;
  float vB = voronoi(p + vec2(split, 0.0), tC).x;

  float edge = smoothstep(0.02, 0.08, abs(vG - 0.35));
  vec3 facet = vec3(1.0 - vR, 1.0 - vG, 1.0 - vB);

  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.6));
  vec3 normal = normalize(vec3(vR - vB, vG - 0.5, 0.35));
  float spec = pow(max(dot(normal, lightDir), 0.0), 32.0) * sparkleIntensity;

  vec3 col = gemColor.rgb * facet * edge * 0.8 + vec3(spec * 1.6);
  col += (0.008 / (length(uv) + 0.06)) * gemColor.rgb * (1.0 + audioBass);
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
