/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "dataDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "glitchFrequency", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyberCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "glitchMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
float hash12(vec2 p) {
  p = fract(p * vec2(443.897, 441.423));
  p += dot(p, p.yx + 19.19);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.7 + audioBass * 0.5;

  // Horizontal slice glitch displacement
  float sliceY = floor(uv.y * 36.0 * dataDensity);
  float sliceRand = hash12(vec2(sliceY, floor(loopTime * 8.0)));
  float isGlitch = step(1.0 - 0.25 * glitchFrequency, sliceRand);
  float xShift = (sliceRand - 0.5) * chromaSplit * isGlitch * (1.2 + beat);

  vec2 p = uv;
  p.x += xShift;

  // Neon Cyber Data-Stream Lines
  float stream = sin(p.x * 90.0 * dataDensity + sin(p.y * 20.0 + t * 4.0)) * cos(p.y * 50.0 - t * 6.0);
  float streamLine = smoothstep(0.4, 0.95, stream);

  // Blocky HUD noise pattern
  vec2 blockId = floor(p * vec2(24.0, 48.0));
  float blockNoise = step(0.65, hash12(blockId + vec2(floor(t * 3.0))));

  // RGB chromatic split
  vec3 col = vec3(0.0);
  float rVal = streamLine * blockNoise + isGlitch * 0.5;
  float bVal = smoothstep(0.3, 0.9, sin(p.x * 90.0 + chromaSplit * 50.0));

  col += glitchMagenta.rgb * rVal;
  col += cyberCyan.rgb * bVal * 0.8;

  // Subtle scanlines
  col *= 0.85 + 0.15 * sin(gl_FragCoord.y * 1.5);

  gl_FragColor = vec4(col, 1.0);
}
