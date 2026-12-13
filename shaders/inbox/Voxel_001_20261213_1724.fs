/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric 3D Voxel Cube Field Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "faceColor", "TYPE": "color", "DEFAULT": [0.05, 0.08, 0.12, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);

  mat2 isoMat = mat2(1.0, -0.57735, 1.0, 0.57735);
  vec2 isoP = isoMat * uv * gridScale;
  vec2 cell = floor(isoP);
  vec2 f = fract(isoP);

  vec2 waveCenter = vec2(cos(loopTime), sin(loopTime)) * 4.0;
  float distToCenter = length(cell - waveCenter);
  float elevation = sin(distToCenter * 0.8 - loopTime * 2.0) * waveHeight * (1.0 + beat * 0.3);

  float edgeW = 0.04;
  float edgeMask = step(f.x, edgeW) + step(1.0 - edgeW, f.x) + step(f.y, edgeW) + step(1.0 - edgeW, f.y);
  edgeMask = clamp(edgeMask, 0.0, 1.0);

  float shading = (f.x + f.y) * 0.5 + elevation * 0.3;
  vec3 base = faceColor.rgb * (shading + 0.4);
  vec3 edgeCol = edgeColor.rgb;

  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(edgeCol);
    edgeCol = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }

  vec3 col = mix(base, edgeCol * 1.8 * glowIntensity, edgeMask);
  gl_FragColor = vec4(col, 1.0);
}
