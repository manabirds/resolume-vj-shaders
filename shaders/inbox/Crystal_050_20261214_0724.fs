/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Diamond & Caustic Dispersion Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetCount", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "dispersionSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "gemTone", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  return v * mix(vec3(1.0), clamp(abs(fract(h + vec3(0.0, 2.0/3.0, 1.0/3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0), s);
}

float crystalFacet(vec2 p, float facets, float rot) {
  float a = atan(p.y, p.x) + rot;
  float sector = 6.2831853 / facets;
  a = abs(mod(a, sector) - 0.5 * sector);
  float r = length(p);
  return cos(a) * r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.5);
  
  float r = length(uv);
  
  // Crystal Facet Structure
  float f1 = crystalFacet(uv, floor(facetCount), t * 0.25);
  float f2 = crystalFacet(uv, floor(facetCount * 0.7), -t * 0.35);
  float facetPattern = abs(f1 - f2);
  
  // Facet analytical normal for refraction
  float eps = 0.005;
  float dX = crystalFacet(uv + vec2(eps, 0.0), floor(facetCount), t * 0.25) - crystalFacet(uv - vec2(eps, 0.0), floor(facetCount), t * 0.25);
  float dY = crystalFacet(uv + vec2(0.0, eps), floor(facetCount), t * 0.25) - crystalFacet(uv - vec2(0.0, eps), floor(facetCount), t * 0.25);
  vec3 n = normalize(vec3(dX, dY, eps * 3.0));
  
  // 3D Moving Light
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.6));
  float spec = pow(max(dot(n, lightDir), 0.0), 32.0);
  
  // RGB Chromatic Dispersion calculation
  float rRefract = smoothstep(0.02, 0.0, abs(facetPattern - dispersionSplit));
  float gRefract = smoothstep(0.02, 0.0, abs(facetPattern));
  float bRefract = smoothstep(0.02, 0.0, abs(facetPattern + dispersionSplit));
  vec3 prismCol = vec3(rRefract, gRefract, bRefract);
  
  // Caustic Light Rays
  float caustic = pow(abs(sin(atan(uv.y, uv.x) * 6.0 + t * 2.0 + beat)), 12.0) * smoothstep(0.65, 0.1, r);
  
  // Gem Base Color (Sapphire / Emerald / Amethyst)
  vec3 gemCol = hsv(fract(gemTone + hueShift), 0.85, 1.0);
  
  // Composition on Obsidian Black
  vec3 col = vec3(0.0);
  col += prismCol * gemCol * 1.5 * sparkleGlow;
  col += spec * vec3(1.0, 0.95, 0.9) * 2.0;
  col += caustic * mix(gemCol, vec3(1.0), 0.6) * sparkleGlow;
  
  // Central Brilliant Sparkle
  float star = max(0.0, 1.0 - abs(uv.x * uv.y) * 250.0) * smoothstep(0.3, 0.0, r);
  col += star * vec3(1.0, 0.98, 0.9) * (1.0 + beat * 2.0);
  
  // Ring bound mask
  col *= smoothstep(0.65, 0.45, r);
  col = col / (1.0 + col * 0.4);
  
  // Layer 3 strict alpha rule
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
