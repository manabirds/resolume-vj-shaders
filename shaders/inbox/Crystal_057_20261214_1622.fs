/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal & Diamond Facet Overlay",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  vec2 tVec = vec2(cos(loopProgress * tau), sin(loopProgress * tau)) * 0.5;
  
  vec2 st = uv * facetScale;
  vec2 i_st = floor(st);
  vec2 f_st = fract(st);
  
  float minDist = 1.0;
  vec2 cellID = vec2(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 point = hash2(i_st + neighbor);
      point = 0.5 + 0.5 * sin(tau * point + tVec.x);
      vec2 diff = neighbor + point - f_st;
      float dist = length(diff);
      if (dist < minDist) {
        minDist = dist;
        cellID = i_st + neighbor;
      }
    }
  }
  
  // Facet normals
  vec3 N = normalize(vec3(cellID - st, 0.2));
  vec3 L = normalize(vec3(tVec, 0.8));
  
  float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
  
  vec3 col;
  col.r = smoothstep(0.0, 0.1, abs(minDist - 0.1));
  col.g = smoothstep(0.0, 0.1, abs(minDist - (0.1 + dispersion * 0.05)));
  col.b = smoothstep(0.0, 0.1, abs(minDist - (0.1 + dispersion * 0.1)));
  
  vec3 gemTone = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + cellID.x + hueShift * tau);
  col = mix(gemTone, vec3(1.0), spec) * col * glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
