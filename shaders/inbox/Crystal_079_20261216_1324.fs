/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetGrid", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "specularGlint", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 voronoi(vec2 p, vec2 tCirc) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minP = vec2(0.0);
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = sin(n + g + tCirc * 2.0) * 0.45 + 0.5;
      vec2 diff = g + o - f;
      float d = dot(diff, diff);
      if(d < minDist) {
        minDist = d;
        minP = diff;
      }
    }
  }
  return minP;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float bass = (audioBass > 0.001) ? audioBass : pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  vec2 vP = uv * facetGrid;
  vec2 facetNorm2D = voronoi(vP, tCirc);
  vec3 normal = normalize(vec3(facetNorm2D, 0.7));
  
  vec3 lightDir = normalize(vec3(tCirc.x, tCirc.y, 0.9));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 refl = reflect(-viewDir, normal);
  
  float spec = pow(max(dot(refl, lightDir), 0.0), 32.0) * specularGlint;
  float edge = 1.0 - smoothstep(0.0, 0.35, length(facetNorm2D));
  
  float dispR = dot(refl.xy + vec2(0.03 * dispersion, 0.0), lightDir.xy);
  float dispG = dot(refl.xy, lightDir.xy);
  float dispB = dot(refl.xy - vec2(0.03 * dispersion, 0.0), lightDir.xy);
  vec3 rainbow = vec3(pow(max(dispR, 0.0), 4.0), pow(max(dispG, 0.0), 4.0), pow(max(dispB, 0.0), 4.0));
  
  vec3 base = gemColor.rgb * hsv2rgb(vec3(fract(hueShift + 0.6), 0.8, 1.0));
  float mask = smoothstep(0.55, 0.15, length(uv));
  vec3 col = (base * edge * 0.9 + rainbow * 1.3 + vec3(spec * 1.5)) * mask * (1.0 + bass * 0.8);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
