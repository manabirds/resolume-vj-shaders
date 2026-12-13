/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Cyber Data Stream RGB Glitch Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "sliceDisplacement", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "primaryGlitch", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Discrete horizontal slice jitter
  float sliceY = floor(uv.y * streamDensity);
  float sliceRand = hash11(sliceY + floor(t * 8.0));
  float shiftX = 0.0;
  if (sliceRand > 0.65) {
    shiftX = (sin(sliceY * 3.5 + t * 12.0)) * sliceDisplacement * glitchIntensity * (0.5 + beat);
  }

  vec2 guv = uv + vec2(shiftX, 0.0);
  vec3 col = vec3(0.0);

  // RGB Chromatic Split
  float rgbOffset = 0.035 * glitchIntensity * (0.8 + beat);
  float rGrid = abs(fract((guv.x + rgbOffset) * 6.0) - 0.5);
  float gGrid = abs(fract(guv.x * 6.0) - 0.5);
  float bGrid = abs(fract((guv.x - rgbOffset) * 6.0) - 0.5);

  // Scrolling digital scan matrix
  float dataLine = step(0.65, fract(guv.y * streamDensity - t * 4.0 + sin(guv.x * 8.0)));
  col.r += (0.015 / (rGrid + 0.03)) * dataLine * 1.5;
  col.g += (0.015 / (gGrid + 0.03)) * dataLine * primaryGlitch.g * 1.4;
  col.b += (0.015 / (bGrid + 0.03)) * dataLine * primaryGlitch.b * 1.6;

  // Center sharp cyber reticle elements
  float crossH = smoothstep(0.008, 0.0, abs(guv.y)) * smoothstep(0.5, 0.0, abs(guv.x));
  float crossV = smoothstep(0.008, 0.0, abs(guv.x)) * smoothstep(0.5, 0.0, abs(guv.y));
  col += vec3(1.0) * (crossH + crossV) * (0.7 + 0.5 * beat);

  col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
