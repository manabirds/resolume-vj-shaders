/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 6.0, "MAX": 60.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.15 },
    { "NAME": "streamGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

float dataBeam(vec2 uv, float tOffset, float seed) {
  float y = uv.y * 3.0;
  float block = floor(y * 8.0 + seed);
  float shift = (hash11(block) - 0.5) * 1.5 * sin(tOffset * 3.0 + block);
  float x = uv.x + shift;
  float line = abs(fract(x * 6.0 + seed * 2.0) - 0.5);
  return smoothstep(0.08, 0.01, line) * step(0.35, hash11(block + 13.7));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) * (0.4 + audioBass * 0.6);

  float band = floor((uv.y + 1.0) * sliceDensity * 0.5);
  float jitter = (hash11(band + floor(loopTime * 16.0)) - 0.5) * glitchIntensity * 0.15;
  if (fract(band * 0.3 + sin(t)) > 0.65) jitter *= (1.5 + beat);

  vec2 uvGlitch = uv + vec2(jitter, 0.0);
  float split = rgbSplit * (1.0 + beat * 0.8);

  float rStream = dataBeam(uvGlitch + vec2(split, 0.0), t, 1.1);
  float gStream = dataBeam(uvGlitch, t, 3.4);
  float bStream = dataBeam(uvGlitch - vec2(split, 0.0), t, 7.8);

  float gridLine = smoothstep(0.03, 0.0, abs(fract(uvGlitch.y * 18.0 + loopTime * 4.0) - 0.5));
  float centerMask = smoothstep(1.3, 0.3, length(uv));

  vec3 col = vec3(rStream, gStream, bStream) * streamGlow * (1.2 + beat * 0.5);
  col += laserColor.rgb * gridLine * 0.35 * centerMask;

  col = clamp(col, 0.0, 1.4);
  col = col / (1.0 + col * 0.3);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
