/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 5.0, "MAX": 25.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "sideColor", "TYPE": "color", "DEFAULT": [0.9, 0.1, 0.5, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;

  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (gridScale * 0.5);
  vec2 id = floor(iso);
  vec2 f = fract(iso) - 0.5;

  float distOrigin = length(id * 0.15);
  float wave = sin(distOrigin * 3.0 - t + audioBass * 1.5) * waveHeight;

  float topEdge = abs(max(abs(f.x), abs(f.y)) - 0.48);
  float edgeLine = smoothstep(0.08, 0.01, topEdge);

  vec3 faceCol = vec3(0.04, 0.05, 0.08);
  if (f.x > f.y) faceCol += vec3(0.08, 0.07, 0.1);
  else faceCol += vec3(0.03, 0.03, 0.05);

  vec3 neon = mix(edgeColor.rgb, sideColor.rgb, sin(wave * 2.0 + hueShift * 6.28) * 0.5 + 0.5);
  vec3 col = faceCol + neon * edgeLine * glowIntensity * (1.2 + wave * 0.6);

  col += neon * (0.005 / (topEdge + 0.02)) * glowIntensity * (0.4 + audioBass * 0.4);
  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
