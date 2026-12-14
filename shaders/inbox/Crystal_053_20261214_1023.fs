/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Diamond Facets",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.95, 0.3, 0.85, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0/3.0, 2.0/3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec3 applyHue(vec3 col, float shift) {
  vec3 h = rgb2hsv(col);
  h.x = fract(h.x + shift);
  return hsv2rgb(h);
}

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, float loopRad) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  vec2 mPos;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * vec2(sin(loopRad + 6.2831 * o.x), cos(loopRad + 6.2831 * o.y));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mPos = n + g;
      }
    }
  }
  return vec3(mr, md);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopRad = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * facetDensity;
  float distCenter = length(uv);
  float vignette = smoothstep(0.7, 0.15, distCenter);

  vec3 vData = voronoiFacets(p, loopRad);
  vec3 facetNorm = normalize(vec3(vData.xy, 0.35));
  vec3 lightDir = normalize(vec3(cos(loopRad * 2.0), sin(loopRad * 2.0), 0.6));

  // Chromatic dispersion
  float specR = pow(max(dot(reflect(-lightDir, normalize(facetNorm + vec3(dispersion, 0.0, 0.0))), vec3(0,0,1)), 0.0), 24.0);
  float specG = pow(max(dot(reflect(-lightDir, facetNorm), vec3(0,0,1)), 0.0), 24.0);
  float specB = pow(max(dot(reflect(-lightDir, normalize(facetNorm - vec3(dispersion, 0.0, 0.0))), vec3(0,0,1)), 0.0), 24.0);

  vec3 specCol = vec3(specR, specG, specB) * sparkleIntensity * (1.2 + beatPulse * 0.8);
  vec3 baseGem = mix(gemColor.rgb, accentColor.rgb, sin(vData.z * 12.0 + loopRad) * 0.5 + 0.5);

  // Facet edge highlights
  float edgeGlow = smoothstep(0.08, 0.0, abs(vData.z - 0.25)) * 0.8;

  vec3 finalCol = (baseGem * 0.35 + specCol + edgeGlow * accentColor.rgb) * vignette;
  finalCol = applyHue(finalCol, hueShift);
  finalCol = finalCol / (1.0 + finalCol * 0.5);

  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalCol, alpha);
}
