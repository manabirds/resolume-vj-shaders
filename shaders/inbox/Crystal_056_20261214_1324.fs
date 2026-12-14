/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.07, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 55.0, "MIN": 10.0, "MAX": 90.0 },
    { "NAME": "glowGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

// Voronoi cell facet computation
vec3 voronoiFacets(vec2 x, vec2 cT) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.45 * sin(cT.x * 2.0 + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(mr, md);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME * speed / 8.0) * 6.2831853;
  vec2 cT = vec2(cos(loopT), sin(loopT));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  vec2 p = uv * cellScale;
  vec3 v = voronoiFacets(p, cT);
  
  // Facet normal vector
  vec3 N = normalize(vec3(-v.xy, 0.35 + beat * 0.1));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 L = normalize(vec3(cT.x, cT.y, 0.8));
  vec3 H = normalize(L + V);
  
  float spec = pow(max(0.0, dot(N, H)), specularPower) * (1.2 + audioHigh * 0.8);
  
  // RGB Chromatic dispersion along facet normals
  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float fi = float(i) - 1.0;
    vec2 refractUV = uv + N.xy * (dispersion * fi);
    float facetLine = smoothstep(0.04, 0.0, abs(length(refractUV) * 2.0 - length(v.xy)));
    col[i] = facetLine + spec * (0.8 + 0.2 * fi);
  }
  
  // Rich jewel caustics and highlights
  vec3 gemTone = 0.5 + 0.5 * cos(vec3(0.0, 0.33, 0.67) * 6.28 + hueShift * 6.28 + length(uv) * 3.0);
  col += gemTone * spec * 0.8;
  col += gemTone * (0.015 / (v.z + 0.02)) * glowGain;
  
  // Mask for center focus & negative space
  col *= smoothstep(1.3, 0.4, length(uv));
  
  // Layer 3 Max-channel Alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
