/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "specularSharpness", "TYPE": "float", "DEFAULT": 28.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// 2D Voronoi facet normals generator
vec4 voronoi(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minPoint = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(vec2(sin(dot(n + g, vec2(12.9898, 78.233))), cos(dot(n + g, vec2(93.989, 67.345)))) + t) * 0.5 + 0.5;
      vec2 diff = g + o - f;
      float d = dot(diff, diff);
      if (d < minDist) {
        minDist = d;
        minPoint = diff;
      }
    }
  }
  return vec4(minPoint, sqrt(minDist), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Facet cell lookup with dispersion
  vec4 cell = voronoi(uv * facetScale, t);
  vec3 norm = normalize(vec3(cell.xy, 0.45));
  
  // Moving 3D prism light source
  vec3 lightDir = normalize(vec3(cos(t * 1.5) * 0.8, sin(t * 1.2) * 0.8, 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  
  // Chromatic refraction split for R, G, B
  float diffR = max(dot(norm, lightDir), 0.0);
  float diffG = max(dot(normalize(norm + vec3(chromaSplit, 0.0, 0.0)), lightDir), 0.0);
  float diffB = max(dot(normalize(norm - vec3(chromaSplit, 0.0, 0.0)), lightDir), 0.0);
  
  // Glinting diamond specular
  float spec = pow(max(dot(reflect(-lightDir, norm), viewDir), 0.0), specularSharpness);
  
  // Gem facet borders
  float edge = smoothstep(0.03, 0.0, abs(cell.z - 0.35));
  
  vec3 col = vec3(diffR, diffG, diffB) * gemColor.rgb + vec3(spec * 1.2) + edge * vec3(0.8, 0.9, 1.0);
  col *= (1.0 + beat * 0.4) * smoothstep(0.85, 0.25, length(uv));
  
  if (hueShift > 0.001) {
    col = hsv2rgb(fract(vec3(hueShift + cell.z * 0.5, 0.85, max(col.r, max(col.g, col.b)))));
  }
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
