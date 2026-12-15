/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Diamond Facets and Caustic Rays",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "refractIndex", "TYPE": "float", "DEFAULT": 1.45, "MIN": 1.1, "MAX": 2.5 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
vec2 voronoi(vec2 p) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minPt = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec3 p3 = fract(vec3(n + g, 1.0).xyx * 0.1031);
      p3 += dot(p3, p3.yzx + 33.33);
      vec2 o = fract((p3.xx + p3.yz) * p3.zy);
      vec2 diff = g + o - f;
      float d = dot(diff, diff);
      if (d < minDist) {
        minDist = d;
        minPt = diff;
      }
    }
  }
  return vec2(sqrt(minDist), length(minPt));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float ang = tLoop * 6.2831853;
  vec2 tCirc = vec2(cos(ang), sin(ang)) * 0.6;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 vCoord = uv * cellDensity + tCirc;
  vec2 v = voronoi(vCoord);
  float facetNorm = v.x;

  float eps = 0.01;
  vec2 grad = vec2(
    voronoi(vCoord + vec2(eps, 0.0)).x - voronoi(vCoord - vec2(eps, 0.0)).x,
    voronoi(vCoord + vec2(0.0, eps)).x - voronoi(vCoord - vec2(0.0, eps)).x
  );
  vec3 n = normalize(vec3(-grad, eps * refractIndex));

  vec3 lightDir = normalize(vec3(cos(ang * 1.5) * 0.7, sin(ang * 1.5) * 0.7, 0.5));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfV = normalize(lightDir + viewDir);
  float spec = pow(clamp(dot(n, halfV), 0.0, 1.0), 32.0) * 3.0;

  float rDisp = voronoi(vCoord + grad * dispersion).x;
  float gDisp = voronoi(vCoord).x;
  float bDisp = voronoi(vCoord - grad * dispersion).x;
  vec3 caustic = vec3(pow(rDisp, 8.0), pow(gDisp, 8.0), pow(bDisp, 8.0)) * causticPower * 6.0;

  float diamondMask = smoothstep(0.85, 0.2, length(uv));
  vec3 col = (gemColor.rgb * caustic + vec3(1.0) * spec) * diamondMask * glowIntensity;
  col += vec3(0.9, 0.3, 1.0) * pow(v.y, 4.0) * 0.6 * diamondMask;
  col *= (1.0 + beat * 0.6);

  col = col / (1.0 + col * 0.35);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
