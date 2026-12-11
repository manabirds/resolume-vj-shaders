/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeWidth", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.02, "MAX": 0.2 },
    { "NAME": "neonGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "wireColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.85, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  vec2 p = uv * gridScale;
  const mat2 iso = mat2(1.7320508, 1.0, -1.7320508, 1.0);
  vec2 isoCoord = iso * p * 0.5;
  vec2 id = floor(isoCoord);
  vec2 f = fract(isoCoord);
  
  float distOrigin = length(id * 0.18);
  float wave = sin(distOrigin * 3.5 - loopTheta) * cos(id.x * 0.35 + loopTheta * 0.5) * waveHeight;
  wave += (audioBass * 0.5) * sin(distOrigin * 5.0 - loopTheta * 2.0);
  
  vec3 faceLighting = vec3(0.12);
  vec3 edgeLight = vec3(0.0);
  float edgeDist = 0.0;
  
  if (f.x + f.y < 1.0) {
    if (f.x > f.y) {
      faceLighting = vec3(0.25, 0.27, 0.32) * (0.8 + 0.3 * sin(wave));
      edgeDist = min(f.y, min(1.0 - f.x, f.x - f.y));
    } else {
      faceLighting = vec3(0.15, 0.17, 0.22) * (0.8 + 0.3 * sin(wave));
      edgeDist = min(f.x, min(1.0 - f.y, f.y - f.x));
    }
  } else {
    faceLighting = vec3(0.45, 0.48, 0.55) * (0.9 + 0.35 * cos(wave));
    vec2 nf = 1.0 - f;
    edgeDist = min(nf.x, min(nf.y, abs(nf.x - nf.y)));
  }
  
  float lineMask = 1.0 - smoothstep(0.0, edgeWidth, edgeDist);
  float glowMask = exp(-edgeDist * 22.0) * neonGlow;
  
  vec3 baseNeon = hsv2rgb(vec3(fract(wireColor.r + hueShift + distOrigin * 0.1 + wave * 0.2), 0.85, 1.0));
  edgeLight = baseNeon * (lineMask * 1.5 + glowMask);
  
  vec3 finalColor = faceLighting * 0.4 + edgeLight;
  finalColor *= clamp(1.4 - length(uv) * 0.9, 0.0, 1.0);
  
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
