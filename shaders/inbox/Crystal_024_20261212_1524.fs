/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Facet Caustic Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "gemTone", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] },
    { "NAME": "lightGlint", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "refractionPower", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// 2D Hash function
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Seamless Voronoi Facet Cell with cell ID and distance
vec3 voronoiFacets(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      // Loop motion in circle
      o = 0.5 + 0.4 * vec2(cos(t + o.x * 6.2831853), sin(t + o.y * 6.2831853));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Perfectly seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;

  // Voronoi Facets
  vec2 p = uv * cellDensity;
  vec3 v1 = voronoiFacets(p, loopAngle);
  vec3 v2 = voronoiFacets(p + vec2(0.03, 0.0), loopAngle);
  vec3 v3 = voronoiFacets(p + vec2(0.0, 0.03), loopAngle);

  // Planar facet normal calculation
  vec3 n = normalize(vec3(-(v2.x - v1.x) * 15.0, -(v3.x - v1.x) * 15.0, 1.0));
  
  // Dynamic moving light source
  vec3 lightPos = vec3(cos(loopAngle) * 2.0, sin(loopAngle) * 2.0, 1.5);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  
  // Sharp specular diamond glints
  vec3 h = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float spec = pow(max(dot(n, h), 0.0), 64.0) * lightGlint;

  // Chromatic dispersion (refraction split)
  vec3 col = vec3(0.0);
  float spread = dispersion * (1.0 + audioHigh * 0.5);
  for (int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * spread;
    vec3 vDisp = voronoiFacets(p + n.xy * refractionPower + vec2(shift), loopAngle);
    // Facet borders acting as internal prisms
    float edge = 1.0 - smoothstep(0.0, 0.12, vDisp.x);
    col[c] = edge * 0.8;
  }

  // Gemstone base coloration
  col += gemTone.rgb * (v1.x * 0.45 + (1.0 - length(uv)) * 0.3);
  col += vec3(spec * 1.5);

  // Sharp Caustic Rays radiating from center
  float caustA = atan(uv.y, uv.x);
  float caustR = length(uv);
  float rays = sin(caustA * 16.0 + loopAngle * 2.0 + sin(caustR * 12.0));
  rays = pow(max(rays, 0.0), 4.0) * exp(-caustR * 1.8);
  col += gemTone.rgb * rays * 1.2 * (1.0 + audioBass * 0.8);

  // Hue shift transformation
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
