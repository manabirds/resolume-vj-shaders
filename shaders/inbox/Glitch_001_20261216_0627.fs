/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Cyber Data Stream & RGB Split Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "splitWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonPink", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.65, 1.0] },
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
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioBass);

  float lineIdx = floor(uv.y * streamDensity);
  float lineRnd = hash11(lineIdx + floor(cycle * 16.0));
  float streamSpeed = (lineRnd - 0.5) * 6.0;
  float streamX = fract(uv.x + streamSpeed * cycle + sin(loopTheta + lineIdx));

  float packet = step(0.65, streamX) * step(lineRnd, 0.65 + beat * 0.25);
  float pulseWave = smoothstep(0.06, 0.0, abs(sin(uv.y * 3.0 + loopTheta * 2.0)));

  float split = splitWidth * (0.5 + 0.5 * sin(lineIdx * 0.8 + loopTheta)) * (1.0 + beat);
  float blockR = step(0.65, fract(uv.x + split + streamSpeed * cycle));
  float blockB = step(0.65, fract(uv.x - split + streamSpeed * cycle));

  vec3 col = vec3(0.0);
  col += neonPink.rgb * blockR * packet * 0.9;
  col += vec3(0.2, 1.0, 0.4) * streamX * packet * 0.4;
  col += neonCyan.rgb * blockB * packet * 0.9;
  col += neonCyan.rgb * pulseWave * 0.45;

  col *= glowIntensity;
  float mask = smoothstep(1.3, 0.2, length(uv));
  col *= mask;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
