/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 24.0, "MIN": 10.0, "MAX": 50.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.3 + 0.7 * audioBass);

  // Isometric Hexagonal transformation
  vec2 p = uv * gridScale;
  const mat2 isoMat = mat2(1.0, 0.57735, 0.0, 1.1547);
  vec2 isoCoord = isoMat * p;
  vec2 gid = floor(isoCoord);
  vec2 gfract = fract(isoCoord);

  // Undulating wave height computation
  vec2 centerDist = gid / gridScale;
  float dist = length(centerDist);
  float wave = sin(dist * 6.0 - tLoop) * cos(centerDist.x * 4.0 + tLoop * 0.5) * waveHeight;
  wave += beat * 0.3 * exp(-dist * 2.0);

  // Isometric cube face decomposition (Top, Left, Right)
  float edge = 0.0;
  float faceShade = 0.2;
  vec3 faceCol = vec3(0.05, 0.06, 0.08);

  if (gfract.y > gfract.x && (1.0 - gfract.y) > gfract.x) {
    faceShade = 0.9; // Top face
    edge = min(min(gfract.x, gfract.y), min(1.0 - gfract.x, 1.0 - gfract.y));
    faceCol = mix(faceCol, primaryColor.rgb * 0.4, 0.35 + 0.4 * wave);
  } else if (gfract.x > 0.5) {
    faceShade = 0.45; // Right face
    edge = min(gfract.y, 1.0 - gfract.x);
    faceCol = mix(faceCol, accentColor.rgb * 0.3, 0.3);
  } else {
    faceShade = 0.3; // Left face
    edge = min(1.0 - gfract.y, gfract.x);
    faceCol = mix(faceCol, primaryColor.rgb * 0.2, 0.2);
  }

  float edgeLine = smoothstep(0.08, 0.0, edge);
  vec3 glowTint = hsv2rgb(vec3(hueShift + wave * 0.2, 0.85, 1.0));
  vec3 finalCol = faceCol * faceShade + edgeLine * glowTint * edgeGlow * (1.0 + wave);
  finalCol += exp(-dist * 3.0) * primaryColor.rgb * 0.25;

  finalCol = finalCol / (1.0 + finalCol * 0.3);
  gl_FragColor = vec4(finalCol, 1.0);
}
