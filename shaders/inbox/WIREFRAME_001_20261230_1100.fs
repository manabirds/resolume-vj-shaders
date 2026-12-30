/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin terraced wireframe mountain flanks rush past a skimming cockpit viewpoint on either side of a crisp horizon hairline etched cleanly beneath an empty pitch-black sky.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = shapeAudio(uAudioLow);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float horizonY = 0.02;
  vec3 col = vec3(0.0);
  
  // Below horizon perspective frustum projection
  if (uv.y < horizonY) {
    float depth = 1.0 / max(horizonY - uv.y, 0.002);
    vec2 pPlane = vec2(uv.x * depth, depth);
    
    // Forward velocity scroll
    float scrollZ = pPlane.y * 0.4 + (TIME * uSpeed * 3.0);
    
    // Terrain ridge displacement: canyon valley mask in center
    float lateral = abs(pPlane.x) * 0.5;
    float valley = smoothstep(0.4, 2.5, lateral);
    float ridges = (sin(pPlane.x * 2.0) * 0.3 + sin(scrollZ * 0.8) * 0.2) * valley * uMountainHeight;
    
    // Terracing quantization
    ridges = floor(ridges * 4.0) / 4.0;
    
    // Orthogonal grid lines
    vec2 gridCoord = vec2(pPlane.x * uGridDensity, (scrollZ + ridges * 1.5) * uGridDensity);
    vec2 gridDist = abs(fract(gridCoord - 0.5) - 0.5) / fwidth(gridCoord);
    float lineMask = 1.0 - min(min(gridDist.x, gridDist.y), 1.0);
    
    // Perspective fog falloff
    float fog = exp(-depth * 0.04);
    
    // Color gradient: Cyan vector lines with Ice-blue crest highlights
    vec3 gridCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.8, 0.95, 1.0), smoothstep(0.2, 0.6, ridges));
    col = lineMask * gridCol * (1.2 + kick * 0.8) * fog;
  }
  
  // Horizon razor hairline & convergence bloom
  float hDist = abs(uv.y - horizonY);
  float horizonLine = smoothstep(0.003, 0.0002, hDist);
  float hGlow = exp(-hDist * 32.0) * uHorizonGlow * (1.0 + kick * 1.5);
  
  col += horizonLine * vec3(1.0, 1.0, 1.0) * 1.5;
  col += hGlow * vec3(0.0, 0.75, 1.0) * 0.8;
  
  // Soft peripheral vignette
  col *= smoothstep(0.9, 0.4, abs(uv.x));
  
  // Black floor cut & Alpha output
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
