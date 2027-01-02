/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A pitch-black gravitational shadow sits framed by a Doppler-brightened accretion ring and whipping solar-corona plasma filaments flaring outward into pure black.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453123); }

float noisePolar(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float n = i.x + i.y * 57.0;
  return mix(mix(hash(n), hash(n + 1.0), f.x),
             mix(hash(n + 57.0), hash(n + 58.0), f.x), f.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  // Relativistic accretion swirl
  float warpedAngle = theta + uSwirl / max(r, 0.05) - t;
  vec2 pCoords = vec2(warpedAngle * 2.5, r * 12.0);
  
  // Corona plasma filaments via multi-scale polar noise
  float n1 = noisePolar(pCoords);
  float n2 = noisePolar(pCoords * 2.1 - vec2(t * 1.5, 0.0));
  float plasma = n1 * 0.65 + n2 * 0.35;
  
  // Corona exponential halo with bass expansion
  float dynamicRad = uRadius * (1.0 + lowKick * 0.15);
  float coronaDist = abs(r - dynamicRad);
  float coronaFalloff = exp(-coronaDist * (uCorona - lowKick * 2.2));
  
  // Doppler relativistic asymmetric brightness (approaching side boost)
  float doppler = 0.55 + 0.45 * sin(theta + 1.2);
  
  // Color palette: hot core white, electric cyan, golden relativistic edge
  vec3 colRing = mix(vec3(0.0, 0.85, 1.0), vec3(1.0, 0.72, 0.2), smoothstep(dynamicRad, dynamicRad + 0.18, r));
  colRing = mix(colRing, vec3(1.0, 1.0, 1.0), exp(-coronaDist * 28.0));
  
  vec3 col = colRing * coronaFalloff * (0.8 + 0.8 * plasma) * (0.6 + doppler * 0.9);
  col += vec3(1.0, 0.9, 0.7) * exp(-coronaDist * 45.0) * (1.0 + lowKick * 2.5);
  
  // Pure pitch-black occlusion inside event horizon
  float horizonMask = smoothstep(dynamicRad - 0.015, dynamicRad + 0.01, r);
  col *= horizonMask;
  
  // Anti-whiteout tonemap & black floor threshold
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
