/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "streamGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glitchColor1", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] },
    { "NAME": "glitchColor2", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.5, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beatSnap = step(0.7, fract(phase * 2.0)) * (0.6 + 0.4 * audioBass);

  // Horizontal slice displacement
  float sliceIdx = floor((uv.y + 1.0) * sliceDensity * 0.5);
  float sliceRand = hash11(sliceIdx + floor(TIME * 8.0));
  float shiftX = (step(0.75, sliceRand) * (sliceRand - 0.5) * 0.3) * (0.5 + beatSnap);

  vec2 p = uv + vec2(shiftX, 0.0);

  // Cyber vertical data stream bars
  float colIdx = floor((p.x + 1.5) * 18.0);
  float streamSpd = (hash11(colIdx * 12.3) - 0.5) * 6.0;
  float streamY = fract(p.y * 2.0 + TIME * streamSpd);
  float streamBar = step(0.85, streamY) * smoothstep(0.04, 0.01, abs(fract(p.x * 18.0) - 0.5));

  // Dynamic RGB Chromatic Split Waves
  float wave = sin(p.y * 12.0 + tLoop * 4.0);
  float off = splitOffset * (1.0 + beatSnap * 0.8) * (1.0 + wave * 0.5);

  float rPattern = smoothstep(0.04, 0.0, abs(p.x + off) - 0.01) + streamBar;
  float gPattern = smoothstep(0.04, 0.0, abs(p.x) - 0.01);
  float bPattern = smoothstep(0.04, 0.0, abs(p.x - off) - 0.01) + streamBar * 0.8;

  vec3 col = vec3(0.0);
  col += glitchColor1.rgb * vec3(rPattern * 0.3, gPattern, bPattern * 0.4) * streamGlow;
  col += glitchColor2.rgb * vec3(rPattern, gPattern * 0.1, bPattern * 0.9) * streamGlow;

  // Center digital grid reticle
  float gridH = smoothstep(0.003, 0.0, abs(fract(p.y * 10.0) - 0.5) * 0.1);
  col += vec3(0.9, 0.95, 1.0) * gridH * 0.25 * step(length(uv), 0.6);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
