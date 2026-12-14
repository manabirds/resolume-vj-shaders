/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 26.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "topColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "sideColor", "TYPE": "color", "DEFAULT": [0.8, 0.0, 0.6, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  
  mat2 iso = mat2(1.0, 0.57735, -1.0, 0.57735);
  vec2 p = iso * (uv * gridScale);
  vec2 id = floor(p);
  vec2 f = fract(p);

  float distCenter = length(id / gridScale);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float wave = sin(distCenter * 5.0 - t) * cos(id.x * 0.3 + t * 0.5) * waveHeight;
  wave += beat * 0.3 * exp(-distCenter * 2.0);

  float dTop = max(abs(f.x - 0.5), abs(f.y - 0.5));
  float edge = smoothstep(0.48, 0.5, dTop) + smoothstep(0.02, 0.0, dTop);

  vec3 faceShade = vec3(0.08);
  if (f.x + f.y > 1.0) {
    faceShade = vec3(0.25) * (0.7 + 0.3 * sin(id.x));
  } else {
    faceShade = vec3(0.15) * (0.7 + 0.3 * cos(id.y));
  }

  vec3 neon = mix(topColor.rgb, sideColor.rgb, fract(distCenter * 0.4 + hueShift + wave * 0.5));
  vec3 col = faceShade * (0.8 + wave * 0.4) + neon * edge * edgeGlow;

  col *= smoothstep(1.8, 0.2, length(uv));
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
