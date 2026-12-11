/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 15.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.8 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonAccent", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "amberAccent", "TYPE": "color", "DEFAULT": [1.0, 0.55, 0.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv * gridScale;

  vec2 s = vec2(1.0, 1.7320508);
  vec4 h = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 r = vec4(p - h.xy * s, p - (h.zw + 0.5) * s);
  vec2 cell = dot(r.xy, r.xy) < dot(r.zw, r.zw) ? r.xy : r.zw;
  vec2 cellId = p - cell;

  float t = fract(TIME * speed * 0.125 + phase * 0.25) * 6.2831853;
  float dist = length(cellId * 0.35);
  float wave = sin(dist - t) * waveHeight + (audioBass * 0.4) * sin(dist * 2.0 - t * 2.0);

  float a = atan(cell.y, cell.x);
  float sector = floor(fract(a / 6.2831853 + 0.5) * 3.0);

  vec3 shade = vec3(0.04);
  if (sector == 0.0) shade = vec3(0.48) + wave * 0.15;
  else if (sector == 1.0) shade = vec3(0.24) + wave * 0.08;
  else shade = vec3(0.08) + wave * 0.03;

  float edge = smoothstep(0.45, 0.49, max(abs(cell.x), abs(cell.y * 1.15)));
  vec3 edgeCol = mix(neonAccent.rgb, amberAccent.rgb, 0.5 + 0.5 * sin(cellId.x + t));

  vec3 col = shade + edgeCol * edge * edgeGlow * (1.1 + audioMed * 0.6);
  col = hsv2rgb(hsv2rgb(col).xyz + vec3(hueShift, 0.0, 0.0));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
