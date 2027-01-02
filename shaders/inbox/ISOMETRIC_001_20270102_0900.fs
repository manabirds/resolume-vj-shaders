/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hollow isometric wireframe cubes float along an asymmetric diagonal wave crest, expanding and rotating gently inside wide expanses of pitch-black space.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 0.85 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.0, "MAX": 3.14 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash2D(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float lowKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5);
  
  // Isometric skewed 3-axis transform
  mat2 isoMat = mat2(1.0, 0.57735, -1.0, 0.57735);
  vec2 isoP = isoMat * uv * uCellDensity;
  vec2 cellId = floor(isoP);
  vec2 cellF = fract(isoP) - 0.5;
  
  // Cell sparsity dropout so background stays clean for layering
  float rnd = hash2D(cellId);
  if (rnd < uFillDropout) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  // Diagonal sweeping luminous wave
  vec2 waveDir = vec2(cos(uDirection), sin(uDirection));
  float wavePos = dot(uv, waveDir) - t * 0.5;
  float waveDist = abs(fract(wavePos + 0.5) - 0.5);
  float waveIntensity = smoothstep(uWaveWidth, 0.0, waveDist) * (1.0 + lowKick * 1.5);
  
  // Wireframe isometric cube 3-axes distance field
  vec2 p = cellF;
  float d1 = abs(p.y); // Horizontal midline
  float d2 = abs(p.y - 0.57735 * p.x); // Axis 120 deg
  float d3 = abs(p.y + 0.57735 * p.x); // Axis 240 deg
  float edgeMin = min(d1, min(d2, d3));
  
  // Outer hexagonal boundary
  float hexB = max(abs(p.y), abs(p.x * 0.57735 + p.y * 0.5));
  float hexEdge = abs(hexB - 0.42);
  float wireD = min(edgeMin, hexEdge);
  
  float fw = max(fwidth(wireD), 0.001);
  float wire = smoothstep(fw * 1.8, 0.0, wireD) + exp(-wireD * 35.0) * 0.4;
  
  // Palette: ice-white, electric cyan, and deep indigo
  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(0.9, 0.95, 1.0), waveIntensity);
  col = mix(col, vec3(0.4, 0.2, 1.0), rnd);
  col *= wire * waveIntensity * uGlow;
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
