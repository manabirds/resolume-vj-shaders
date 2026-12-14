/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "glitterBoost", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec2 voronoi(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minP = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(n + g + vec2(cos(t), sin(t)) * 1.5) * 0.5 + 0.5;
      float d = length(g + o - f);
      if (d < minDist) {
        minDist = d;
        minP = g + o;
      }
    }
  }
  return vec2(minDist, length(minP));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioHigh * 0.5;

  vec2 p = uv * facetCount;
  vec2 vR = voronoi(p + uv * dispersion * 1.2, t);
  vec2 vG = voronoi(p, t);
  vec2 vB = voronoi(p - uv * dispersion * 1.2, t);

  // Facet edges & caustic glitter
  float edgeR = smoothstep(0.02, 0.08, vR.x);
  float edgeG = smoothstep(0.02, 0.08, vG.x);
  float edgeB = smoothstep(0.02, 0.08, vB.x);

  vec3 facetCol = vec3(edgeR, edgeG, edgeB) * gemColor.rgb;

  // Specular facet flash
  float spec = pow(max(1.0 - vG.x, 0.0), 18.0) * glitterBoost * (1.2 + beat);
  vec3 col = facetCol * 0.4 + vec3(spec * 1.5);

  // Center gem containment mask
  col *= smoothstep(0.8, 0.15, length(uv));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
