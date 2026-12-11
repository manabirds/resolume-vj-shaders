/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.85, 0.4, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

float voronoiFacet(vec2 p, out vec2 cellNorm) {
  vec2 ip = floor(p);
  vec2 fp = fract(p);
  float minDist = 8.0;
  vec2 minP = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(ip + g);
      vec2 delta = g + o - fp;
      float d = dot(delta, delta);
      if (d < minDist) {
        minDist = d;
        minP = delta;
      }
    }
  }
  cellNorm = normalize(minP + vec2(0.001));
  return sqrt(minDist);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioHigh * 0.5;
  
  // Orbiting prismatic light angle
  vec2 rotUV = vec2(uv.x * cos(loopT * 0.2) - uv.y * sin(loopT * 0.2), uv.x * sin(loopT * 0.2) + uv.y * cos(loopT * 0.2));
  
  vec2 normR, normG, normB;
  float fR = voronoiFacet(rotUV * facetCount + vec2(dispersion, 0.0), normR);
  float fG = voronoiFacet(rotUV * facetCount, normG);
  float fB = voronoiFacet(rotUV * facetCount - vec2(dispersion, 0.0), normB);
  
  // 3D light highlight simulation across prism facets
  vec3 lDir = normalize(vec3(cos(loopT), sin(loopT), 0.6));
  float specR = pow(max(dot(vec3(normR, 0.6), lDir), 0.0), 32.0);
  float specG = pow(max(dot(vec3(normG, 0.6), lDir), 0.0), 32.0);
  float specB = pow(max(dot(vec3(normB, 0.6), lDir), 0.0), 32.0);
  
  // Caustic facet edges
  float edge = smoothstep(0.35, 0.02, fG) * 1.5;
  float sparkle = pow(fract(sin(dot(floor(rotUV * facetCount), vec2(19.3, 47.1))) * 43758.5), 18.0) * 8.0 * (1.0 + beat);
  
  vec3 specCol = vec3(specR, specG, specB) * (1.8 + beat * 0.5);
  vec3 tint = hsv2rgb(vec3(fract(hueShift + 0.75), 0.75, 1.0)) * gemColor.rgb;
  
  vec3 col = (specCol + vec3(edge * 0.4) + vec3(sparkle)) * tint * sparkleGlow;
  
  // Negative space mask for crisp Layer 3 blending
  col *= smoothstep(0.9, 0.2, length(uv));
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
