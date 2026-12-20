/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Prismatic Crystal Facet Caustic Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "sparkle", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 uv, float t) {
  vec2 n = floor(uv);
  vec2 f = fract(uv);
  float mDist1 = 8.0;
  float mDist2 = 8.0;
  vec2 mPoint = vec2(0.0);
  
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 animated = 0.5 + 0.45 * vec2(cos(t + o.x * 6.2831853), sin(t + o.y * 6.2831853));
      vec2 r = g + animated - f;
      float d = dot(r, r);
      if (d < mDist1) {
        mDist2 = mDist1;
        mDist1 = d;
        mPoint = r;
      } else if (d < mDist2) {
        mDist2 = d;
      }
    }
  }
  return vec3(sqrt(mDist1), sqrt(mDist2), atan(mPoint.y, mPoint.x));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + 0.8 * audioMed);
  
  // Facet coordinates with dispersion channels
  vec2 p = uv * scale;
  vec3 vR = voronoiFacets(p * (1.0 + dispersion), t);
  vec3 vG = voronoiFacets(p, t);
  vec3 vB = voronoiFacets(p * (1.0 - dispersion), t);
  
  // Edge border calculation (stained facet lines)
  float borderR = smoothstep(0.01, 0.06, vR.y - vR.x);
  float borderG = smoothstep(0.01, 0.06, vG.y - vG.x);
  float borderB = smoothstep(0.01, 0.06, vB.y - vB.x);
  
  // Prism caustics and sharp internal reflection
  float caustic = pow(1.0 - (vG.y - vG.x), 5.0) * 2.2;
  float sparkleR = pow(abs(cos(vR.z * 3.0 + t)), 24.0);
  float sparkleG = pow(abs(cos(vG.z * 3.0 + t * 1.1)), 24.0);
  float sparkleB = pow(abs(cos(vB.z * 3.0 + t * 1.2)), 24.0);
  
  vec3 col = vec3(0.0);
  col.r = (1.0 - borderR) * 0.9 + caustic * 0.6 + sparkleR * sparkle;
  col.g = (1.0 - borderG) * 0.9 + caustic * 0.7 + sparkleG * sparkle;
  col.b = (1.0 - borderB) * 0.9 + caustic * 1.0 + sparkleB * sparkle;
  
  // Gem tint & circular mask overlay
  vec3 tint = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0));
  col *= mix(tint, gemColor.rgb, 0.6) * (1.0 + pulse);
  
  float vignette = smoothstep(0.75, 0.25, r);
  col *= vignette;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
