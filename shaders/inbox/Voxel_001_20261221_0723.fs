/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Wave [Layer2 / Background]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = shapeAudio(uAudioLow);

  vec2 p = uv * uScale;
  vec2 s = vec2(1.7320508, 1.0);
  vec2 a = mod(p, s) - s * 0.5;
  vec2 b = mod(p - s * 0.5, s) - s * 0.5;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = p - gv;

  float distWave = length(id * 0.25) * 2.0 - t;
  float elev = sin(distWave) * cos(id.x * 0.3) * uWaveHeight * (1.0 + kick * 0.6);

  float ang = atan(gv.y, gv.x);
  float sector = floor(mod(ang / 1.04719755 + 3.0, 6.0));

  vec3 faceCol = vec3(0.04, 0.05, 0.08);
  if (sector == 0.0 || sector == 5.0) faceCol *= 2.2;      // Top face
  else if (sector == 1.0 || sector == 2.0) faceCol *= 1.4; // Right face
  else faceCol *= 0.8;                                     // Left face

  float edgeDist = abs(max(abs(gv.x) * 0.866025 + abs(gv.y) * 0.5, abs(gv.y)) - 0.48);
  float fw = max(fwidth(edgeDist), 0.001);
  float neonEdge = smoothstep(fw * 1.5, 0.0, edgeDist);

  vec3 glowColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.7), sin(elev + t) * 0.5 + 0.5);
  vec3 col = faceCol + glowColor * neonEdge * uEdgeGlow * (1.2 + kick * 1.5);
  col += glowColor * (0.015 / max(edgeDist, 0.005)) * 0.4;

  gl_FragColor = vec4(col, 1.0);
}
