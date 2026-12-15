/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "gemTint", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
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

// 2D Voronoi facet normal and distance
vec4 voronoiFacet(vec2 p, float timeAng) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float mDist = 8.0;
  vec2 mPoint = vec2(0.0);
  vec2 mCell = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      // Seamless motion loop
      vec2 offset = 0.4 * vec2(sin(timeAng + 6.2831853 * o.x), cos(timeAng + 6.2831853 * o.y));
      vec2 r = g + o + offset - f;
      float d = dot(r, r);
      if (d < mDist) {
        mDist = d;
        mPoint = r;
        mCell = n + g;
      }
    }
  }
  vec3 norm = normalize(vec3(mPoint, 0.45));
  return vec4(norm, sqrt(mDist));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeAng = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Facet field
  vec2 p = uv * facetScale;
  vec4 vf = voronoiFacet(p, timeAng);
  vec3 n = vf.xyz;

  // 3D light & viewer
  vec3 lightDir = normalize(vec3(cos(timeAng * 0.5), sin(timeAng * 0.7), 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  
  // Chromatic dispersion (RGB refraction split)
  vec3 col = vec3(0.0);
  for (int ch = 0; ch < 3; ch++) {
    float eta = 1.3 + float(ch) * 0.12 * dispersion;
    vec3 refVec = refract(-viewDir, n, 1.0 / eta);
    float diff = max(dot(refVec, lightDir), 0.0);
    float spec = pow(max(dot(reflect(-lightDir, n), viewDir), 0.0), 32.0);
    col[ch] = diff * 0.6 + spec * sparkleIntensity;
  }

  // Internal caustic glow & facet edges
  float edge = smoothstep(0.0, 0.15, vf.w);
  float caustic = pow(vf.w * (1.0 + beatPulse), 2.5) * causticGlow;
  
  vec3 gem = gemTint.rgb;
  col = col * gem + caustic * gem * 1.5;
  col += vec3(edge * 0.2);
  
  // Hue shift and tint
  vec3 hsv = vec3(fract(hueShift + timeAng * 0.05), 0.85, 1.0);
  col = mix(col, col * hsv2rgb(hsv), 0.4);

  // Vignette
  col *= smoothstep(1.2, 0.2, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
