/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitterGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "sparkColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.9, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// 2D Voronoi Crystal Cell & Facet Normal
vec3 voronoiFacet(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(mr, sqrt(md));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatFlash = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv / max(scale, 0.2);
  float rad = length(p);

  // Facet Normals
  vec3 facet = voronoiFacet(p * 4.5, tLoop);
  vec3 norm = normalize(vec3(facet.xy, 0.4));

  // RGB Chromatic Dispersion
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  float rDisp = pow(max(dot(reflect(-lightDir, normalize(norm + vec3(dispersion, 0.0, 0.0))), vec3(0.0,0.0,1.0)), 0.0), 28.0);
  float gDisp = pow(max(dot(reflect(-lightDir, norm), vec3(0.0,0.0,1.0)), 0.0), 28.0);
  float bDisp = pow(max(dot(reflect(-lightDir, normalize(norm - vec3(dispersion, 0.0, 0.0))), vec3(0.0,0.0,1.0)), 0.0), 28.0);
  vec3 specDisp = vec3(rDisp, gDisp, bDisp) * 1.6 * glitterGlow;

  // Diamond gem shading & Caustic light rays
  float edge = smoothstep(0.02, 0.08, facet.z);
  vec3 col = mix(gemColor.rgb, sparkColor.rgb, sin(facet.z * 12.0 + tLoop) * 0.5 + 0.5);
  col = col * (0.3 + 0.7 * edge) + specDisp;
  
  // Central Brilliant Gem Cut Boundary
  float diamondDist = max(abs(p.x) + abs(p.y), max(abs(p.x * 1.4), abs(p.y * 1.4)));
  float border = smoothstep(0.55, 0.52, diamondDist);
  col *= border;
  
  // Facet sharp neon edge highlight
  col += vec3(1.0) * smoothstep(0.05, 0.01, facet.z) * border * 0.7;
  col += sparkColor.rgb * beatFlash * 0.4 * border;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
