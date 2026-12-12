/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sliceFrequency", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "glitchAccent", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.5, 1.0] }
  ]
}*/
float cyberStream(vec2 p, float seed) {
  float col = floor(p.x * density);
  float streamSpeed = sin(col * 77.123) * 2.0 + 3.0;
  float y = fract(p.y + streamSpeed * seed + sin(col * 12.3));
  float charBlock = step(0.2, fract(p.y * 40.0));
  return pow(1.0 - y, 4.0) * charBlock;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  // Dynamic horizontal displacement slice
  float slice = floor(uv.y * sliceFrequency);
  float sliceShift = sin(slice * 45.13 + floor(phase * 4.0) * 8.32);
  float sliceActive = step(0.65, abs(sliceShift));
  uv.x += sliceShift * sliceActive * 0.08 * (1.0 + audioBass);

  // RGB split channels
  float split = rgbSplit * (1.0 + beat * 0.8 + audioBass * 0.5);
  float r = cyberStream(uv + vec2(split, 0.0), loopProgress);
  float g = cyberStream(uv, loopProgress);
  float b = cyberStream(uv - vec2(split, 0.0), loopProgress);

  vec3 col = vec3(r, g, b);
  col = col.r * glitchAccent.rgb + col.g * streamColor.rgb + col.b * vec3(0.1, 0.5, 1.0);

  // Energetic horizontal scanline beams
  float scanline = sin(uv.y * 120.0 + t * 4.0);
  col += streamColor.rgb * smoothstep(0.9, 1.0, scanline) * 0.25;

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
  col = mix(col, col * hCol * 1.5, 0.35);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
