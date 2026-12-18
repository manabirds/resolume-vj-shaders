/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "audioBoost", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsl2rgb(float h, float s, float l) {
  vec3 rgb = clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
  return l + s * (rgb - 0.5) * (1.0 - abs(2.0 * l - 1.0));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float bass = (audioBass * 0.6 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4) * audioBoost;

  mat2 iso = mat2(1.0, 0.57735027, -1.0, 0.57735027);
  vec2 pos = iso * uv * gridScale;
  vec2 id = floor(pos);
  vec2 f = fract(pos) - 0.5;

  float distOrigin = length(id / gridScale);
  float h = sin(distOrigin * 3.5 - tLoop) * cos(id.x * 0.35 + id.y * 0.25 + tLoop * 0.5);
  h = (h * 0.5 + 0.5) * waveHeight * (1.0 + bass * 0.8);

  float edge = 1.0 - smoothstep(0.42, 0.48, max(abs(f.x), abs(f.y)));
  float wire = smoothstep(0.43, 0.47, max(abs(f.x), abs(f.y))) * (1.0 - smoothstep(0.47, 0.5, max(abs(f.x), abs(f.y))));

  vec3 faceCol = vec3(0.04, 0.05, 0.08) * (0.6 + 0.4 * h);
  if (f.y > f.x && f.y > -f.x) faceCol *= 1.4;
  else if (f.x > 0.0) faceCol *= 0.8;
  else faceCol *= 0.5;

  vec3 neonCol = hsl2rgb(fract(hueShift + h * 0.5 + distOrigin * 0.2), 0.95, 0.6);
  vec3 col = faceCol * edge + neonCol * wire * glowIntensity * (1.5 + bass * 1.5);
  col += neonCol * 0.06 * (h + 0.2);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
