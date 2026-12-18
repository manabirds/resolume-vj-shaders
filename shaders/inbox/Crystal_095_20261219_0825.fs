/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "specularIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] }
  ]
}*/
vec2 voronoiCell(vec2 p, float loopAngle) {
  vec2 g = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minP = vec2(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 randP = sin(lattice + g * 3.141592 + loopAngle) * 0.4 + 0.5;
      vec2 diff = lattice + randP - f;
      float d = dot(diff, diff);
      if (d < minDist) {
        minDist = d;
        minP = diff;
      }
    }
  }
  return minP;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = fract(TIME * speed * 0.125) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  vec2 p = uv * facetScale;
  vec2 cell1 = voronoiCell(p, loopAngle);
  vec3 norm = normalize(vec3(cell1, 0.45));

  vec3 lightDir = normalize(vec3(cos(loopAngle), sin(loopAngle), 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  vec3 refl = reflect(-lightDir, norm);
  float spec = pow(max(dot(refl, viewDir), 0.0), causticPower + beat * 16.0) * specularIntensity;

  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float shift = float(c - 1) * dispersion;
    vec2 refracted = uv + norm.xy * shift;
    float facetEdge = length(voronoiCell(refracted * facetScale, loopAngle));
    col[c] = smoothstep(0.0, 0.6, facetEdge) * gemColor[c];
  }

  col += vec3(spec);
  col += 0.3 * pow(1.0 - max(dot(norm, viewDir), 0.0), 2.0) * gemColor.rgb;
  if (hueShift > 0.01) col = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + col.g);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
