/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "3D Isometric Voxel Cube Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "edgeWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.2 + 0.4 * audioBass);

  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale;
  vec2 cellId = floor(iso);
  vec2 cellUv = fract(iso);

  float dCenter = length(cellId / gridScale);
  float wave = sin(dCenter * 3.5 - loopTheta) * cos(cellId.x * 0.4 + loopTheta * 0.5);
  wave += beat * sin(dCenter * 5.0 - loopTheta * 2.0);
  wave *= waveHeight;

  float edgeX = min(cellUv.x, 1.0 - cellUv.x);
  float edgeY = min(cellUv.y, 1.0 - cellUv.y);
  float hexLine = min(edgeX, edgeY);
  float lineMask = 1.0 - smoothstep(0.0, edgeWidth, hexLine);

  float faceShade = 0.35 + 0.25 * sin(cellId.x * 0.7 + cellId.y * 0.5);
  if (cellUv.x > cellUv.y) faceShade *= 0.65;
  else faceShade *= 1.15;

  vec3 faceColor = vec3(0.04, 0.06, 0.09) * faceShade * (1.0 + wave * 0.4);
  float colorBlend = 0.5 + 0.5 * sin(cellId.x * 0.3 + cellId.y * 0.2 + loopTheta);
  vec3 edgeNeon = mix(neonCyan.rgb, neonMagenta.rgb, colorBlend) * (1.0 + audioHigh * 0.5);

  vec3 finalColor = faceColor + edgeNeon * lineMask * glowIntensity;
  float vign = smoothstep(1.4, 0.2, length(uv));
  finalColor *= vign;

  vec3 hsv = rgb2hsv(finalColor);
  hsv.x = fract(hsv.x + hueShift);
  finalColor = hsv2rgb(hsv);

  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
