/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "SUMMARY": "High speed cyberpunk neon highway",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserBrightness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "sunSize", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  // Background dark gradient
  vec3 col = vec3(0.01, 0.0, 0.03);
  
  // Retro synthwave neon sun
  vec2 sunUV = uv - vec2(0.0, 0.15);
  float sunDist = length(sunUV);
  if (sunDist < sunSize) {
    float sunLines = sin(sunUV.y * 80.0) * 0.5 + 0.5;
    float mask = smoothstep(sunSize, sunSize - 0.01, sunDist);
    if (sunUV.y < 0.0) {
      mask *= step(0.25, sunLines);
    }
    vec3 sunCol = mix(vec3(1.0, 0.05, 0.5), vec3(1.0, 0.7, 0.0), (sunUV.y + sunSize) / (sunSize * 2.0));
    col = mix(col, sunCol, mask);
  }
  
  // Perspective Neon Highway
  if (uv.y < 0.1) {
    vec3 rayDir = normalize(vec3(uv.x, uv.y - 0.15, 0.8));
    float pZ = -0.8 / rayDir.y;
    vec2 pXZ = rayDir.xz * pZ;
    pXZ.y += t * 8.0;
    
    // Grid lines calculation
    vec2 grid = abs(fract(pXZ * gridDensity - 0.5) - 0.5) / fwidth(pXZ * gridDensity);
    float line = min(grid.x, grid.y);
    float gridPattern = 1.0 - min(line, 1.0);
    
    // Side laser barriers
    float barrier = smoothstep(0.08, 0.0, abs(abs(pXZ.x) - 2.5));
    
    // Distance fog
    float fog = exp(-pZ * 0.08);
    
    vec3 gridCol = hsv2rgb(vec3(fract(hueShift + pZ * 0.02 + t * 0.1), 0.85, 1.0));
    vec3 barrierCol = hsv2rgb(vec3(fract(hueShift + 0.5), 0.9, 1.0));
    
    vec3 groundCol = gridCol * gridPattern * laserBrightness * 1.5;
    groundCol += barrierCol * barrier * 2.0;
    
    col += groundCol * fog;
  }
  
  // Volumetric laser beams fanning out
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angle = (fi - 1.5) * 0.35 + sin(t * 1.5 + fi) * 0.1;
    vec2 beamDir = vec2(sin(angle), cos(angle));
    vec2 beamUV = uv - vec2(0.0, 0.15);
    float d = abs(dot(beamUV, vec2(-beamDir.y, beamDir.x)));
    float beam = smoothstep(0.015, 0.0, d) * step(0.0, dot(beamUV, beamDir));
    
    vec3 beamCol = hsv2rgb(vec3(fract(hueShift + fi * 0.25), 0.8, 1.0));
    col += beamCol * beam * laserBrightness * 0.6 * (1.0 - length(beamUV) * 0.6);
  }
  
  // Subtle bloom / glow and compression
  col *= glowIntensity;
  col = col / (1.0 + col * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}