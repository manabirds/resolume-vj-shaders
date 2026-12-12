/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal & Diamond Facet Refraction",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "crystalDensity", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "dispersionSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glitterIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTone", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

// Fast Voronoi 2D with cell-face normals
vec3 voronoiNormal(vec2 x, float tLoop) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.4 * sin(tLoop + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return normalize(vec3(-mr, 0.35));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * crystalDensity;

  // Triple chromatic dispersion facet normals
  vec3 nR = voronoiNormal(p + vec2(dispersionSplit, 0.0), tLoop);
  vec3 nG = voronoiNormal(p, tLoop);
  vec3 nB = voronoiNormal(p - vec2(dispersionSplit, 0.0), tLoop);

  // Orbiting specular light source
  vec3 lPos = vec3(cos(tLoop), sin(tLoop), 0.7);
  float specR = pow(max(dot(nR, lPos), 0.0), 32.0);
  float specG = pow(max(dot(nG, lPos), 0.0), 32.0);
  float specB = pow(max(dot(nB, lPos), 0.0), 32.0);
  vec3 specular = vec3(specR, specG, specB) * glitterIntensity * 2.5;

  // Internal gemstone facet ambient & refraction
  float facetLight = dot(nG, vec3(0.0, 0.0, 1.0)) * 0.5 + 0.5;
  vec3 baseGem = gemTone.rgb * facetLight * (0.6 + beat * 0.5);

  // Prismatic caustic beams radiating through crystal
  float caustics = pow(abs(sin(nG.x * 12.0 + tLoop * 2.0)), 6.0);
  vec3 causticCol = vec3(0.5 + 0.5 * sin(tLoop + vec3(0.0, 2.0, 4.0))) * caustics * 0.8;

  vec3 col = baseGem + specular + causticCol;

  // Hue shift
  float hA = hueShift * 6.2831853;
  mat2 rot = mat2(cos(hA), -sin(hA), sin(hA), cos(hA));
  col.gb = rot * col.gb;
  col = abs(col);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
