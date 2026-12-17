/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uHeightAmp", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gridUV = iso * (uv * uScale);
  vec2 id = floor(gridUV);
  vec2 gv = fract(gridUV) - 0.5;

  float wave = sin(dot(id, vec2(0.35, 0.45)) + tLoop) * uHeightAmp;
  gv.y -= wave * 0.3;

  float edge = smoothstep(0.48, 0.42, max(abs(gv.x), abs(gv.y)));
  float border = smoothstep(0.40, 0.47, max(abs(gv.x), abs(gv.y)));

  float shade = 0.4;
  if (gv.y > abs(gv.x) * 0.5) shade = 0.85;
  else if (gv.x < 0.0) shade = 0.55;
  else shade = 0.3;

  vec3 faceCol = vec3(0.04, 0.06, 0.09) * shade;
  vec3 neonCol = primaryColor.rgb * border * uEdgeGlow * (1.0 + beat * 0.6);
  vec3 col = (faceCol + neonCol) * edge;

  col *= smoothstep(1.3, 0.4, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
