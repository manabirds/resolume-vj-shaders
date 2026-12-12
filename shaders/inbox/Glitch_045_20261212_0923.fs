/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "streamLines", "TYPE": "float", "DEFAULT": 32.0, "MIN": 12.0, "MAX": 64.0 },
    { "NAME": "shiftAmount", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }
  ]
}*/
float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float stream(vec2 uv, float t, float offset) {
  vec2 suv = uv + vec2(offset, 0.0);
  float lineId = floor(suv.y * streamLines);
  float speedMod = (hash(vec2(lineId, 1.0)) - 0.5) * 4.0;
  float xPos = suv.x + (t * speedMod);
  float blockId = floor(xPos * blockDensity);
  float rnd = hash(vec2(lineId, blockId));
  return step(0.65, rnd) * (1.0 - abs(fract(suv.y * streamLines) - 0.5) * 2.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  float sliceId = floor(uv.y * 14.0);
  float jump = step(0.7, hash(vec2(sliceId, floor(sin(t * 2.0) * 8.0)))) * 0.05;
  uv.x += jump * (1.0 + beat * 0.6);

  float split = shiftAmount * (1.0 + beat * 0.8 + audioBass * 0.6);
  float r = stream(uv, t, split);
  float g = stream(uv, t, 0.0);
  float b = stream(uv, t, -split);

  vec3 col = vec3(r, g, b);
  col += vec3(0.0, 0.9, 1.0) * pow(g, 2.0) * 0.7;
  col += vec3(1.0, 0.1, 0.4) * pow(r, 2.0) * 0.7;

  float scanline = sin(gl_FragCoord.y * 1.5) * 0.15 + 0.85;
  col *= scanline * glowIntensity * (1.0 + audioHigh * 0.5);

  col = col / (1.0 + col * 0.25);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
