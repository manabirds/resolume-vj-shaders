/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Prismatic Crystal & Diamond Facet Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "sparkleColor", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.95, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 voronoiCell(vec2 p, vec2 tCircle) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  vec2 mg = vec2(0.0);
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(n + g + tCircle) * 0.45 + 0.5;
      vec2 r = g + o - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mg = g + o;
      }
    }
  }
  return mg;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  vec2 tCircle = vec2(cos(loopTheta), sin(loopTheta));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioHigh);

  vec2 p = uv * cellDensity;
  vec2 facetR = voronoiCell(p + uv * dispersion * (1.0 + beat), tCircle);
  vec2 facetG = voronoiCell(p, tCircle);
  vec2 facetB = voronoiCell(p - uv * dispersion * (1.0 + beat), tCircle);

  vec3 facetNormal = normalize(vec3(facetG - 0.5, 0.45));
  vec3 lightDir = normalize(vec3(tCircle.x * 0.8, tCircle.y * 0.8, 0.7));
  float spec = pow(max(dot(facetNormal, lightDir), 0.0), 32.0);
  float caustic = pow(sin(dot(facetG, vec2(12.9898, 78.233)) + loopTheta * 2.0) * 0.5 + 0.5, 12.0);

  vec3 col = vec3(0.0);
  col.r = sin(facetR.x * 3.1415) * 0.5 + 0.5;
  col.g = sin(facetG.y * 3.1415) * 0.5 + 0.5;
  col.b = cos((facetB.x + facetB.y) * 1.57) * 0.5 + 0.5;

  col = mix(col * gemColor.rgb, sparkleColor.rgb, spec * 0.85);
  col += sparkleColor.rgb * (spec * 1.2 + caustic * 0.8 + beat * 0.4) * glowIntensity;

  float mask = smoothstep(0.85, 0.25, length(uv));
  col *= mask;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
