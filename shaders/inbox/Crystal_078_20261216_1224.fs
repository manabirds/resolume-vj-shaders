/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetSharpness", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Voronoi cell distance and normal estimation
vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * vec2(cos(t + 6.2831 * o.x), sin(t + 6.2831 * o.y));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
      }
    }
  }
  return vec3(sqrt(md), normalize(mr + vec2(0.0001)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Prismatic multi-channel facet normals
  vec3 vG = voronoi(uv * scale, t);
  vec3 vR = voronoi((uv + vG.yz * dispersion) * scale, t);
  vec3 vB = voronoi((uv - vG.yz * dispersion) * scale, t);

  // Facet normal lighting & specular caustics
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 1.2));
  float specR = pow(max(dot(vec3(vR.yz, 0.7), lightDir), 0.0), 12.0 * facetSharpness);
  float specG = pow(max(dot(vec3(vG.yz, 0.7), lightDir), 0.0), 12.0 * facetSharpness);
  float specB = pow(max(dot(vec3(vB.yz, 0.7), lightDir), 0.0), 12.0 * facetSharpness);

  // Caustic internal prism light rays
  float caustics = pow(1.0 - vG.x, 3.5) * causticPower;
  caustics += (specR + specG + specB) * 0.6;
  caustics *= (1.0 + beat * 0.7);

  // Gem tone refraction tinting (sapphire / emerald / amethyst)
  vec3 gemCol = vec3(
    0.4 + 0.6 * sin(vR.x * 8.0 + hueShift * 6.283),
    0.3 + 0.7 * sin(vG.x * 8.0 + hueShift * 6.283 + 2.094),
    0.8 + 0.2 * sin(vB.x * 8.0 + hueShift * 6.283 + 4.188)
  );

  vec3 col = gemCol * caustics + vec3(specR, specG, specB) * 0.8;
  col *= smoothstep(1.3, 0.2, length(uv)); // Center focus vignette

  // Layer 3 alpha rule
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
