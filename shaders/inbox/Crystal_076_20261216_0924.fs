/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "refractionDispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "lightRot", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 voronoi(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float md = 8.0;
  vec2 mCell = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
      vec2 r = g + o * 0.4 - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mCell = n + g;
      }
    }
  }
  return vec2(sqrt(md), sin(mCell.x * 2.1 + mCell.y * 3.7));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAng = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (1.0 + audioBass);

  vec2 p = uv * facetDensity;
  float eps = 0.04;
  vec2 vCenter = voronoi(p, loopAng);
  vec2 vX = voronoi(p + vec2(eps, 0.0), loopAng);
  vec2 vY = voronoi(p + vec2(0.0, eps), loopAng);

  // Facet Surface Normal
  vec3 norm = normalize(vec3((vX.x - vCenter.x) / eps, (vY.x - vCenter.x) / eps, 0.45));
  vec3 lDir = normalize(vec3(cos(lightRot + loopAng), sin(lightRot + loopAng), 0.7));
  
  // Prismatic Dispersion Channels
  float diffR = max(0.0, dot(norm, refract(lDir, vec3(0,0,1), 0.75 - refractionDispersion * 0.05)));
  float diffG = max(0.0, dot(norm, refract(lDir, vec3(0,0,1), 0.75)));
  float diffB = max(0.0, dot(norm, refract(lDir, vec3(0,0,1), 0.75 + refractionDispersion * 0.05)));
  vec3 dispersion = vec3(pow(diffR, 4.0), pow(diffG, 4.0), pow(diffB, 4.0));

  // Specular Facet Edge Sparkle
  vec3 h = normalize(lDir + vec3(0, 0, 1));
  float spec = pow(max(0.0, dot(norm, h)), 32.0);
  float edge = smoothstep(0.08, 0.02, vCenter.x) * causticPower;

  vec3 col = gemColor.rgb * (dispersion * 1.2 + vec3(spec * 1.5)) + vec3(edge * 0.8);
  col += vec3(0.1, 0.2, 0.4) * (1.0 - length(uv) * 0.8);
  col *= (1.0 + beat * 0.3);

  gl_FragColor = vec4(col, 1.0);
}
