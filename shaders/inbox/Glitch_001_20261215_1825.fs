/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-energy Neon Cyber Data Glitch Waves",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "shiftAmount", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "streamGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  return fract(sin(p * 127.1) * 43758.5453123);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  float cycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) + audioBass * 0.6;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float row = floor(uv.y * sliceDensity);
  float rowRnd = hash11(row + floor(sin(cycle * 4.0) * 10.0));
  
  float isGlitch = step(1.0 - glitchIntensity * 0.5, rowRnd);
  float xShift = (rowRnd - 0.5) * shiftAmount * (1.0 + beat * 2.0) * isGlitch;
  
  float stream = sin((uv.x + xShift) * 40.0 + cycle * 5.0) * 0.5 + 0.5;
  stream *= smoothstep(0.4, 0.0, abs(uv.y + sin(uv.x * 4.0 + cycle) * 0.2));
  
  float barR = sin((uv.x + xShift + shiftAmount) * 20.0 + cycle * 2.0);
  float barG = sin((uv.x + xShift) * 20.0 + cycle * 2.0);
  float barB = sin((uv.x + xShift - shiftAmount) * 20.0 + cycle * 2.0);

  vec3 col = vec3(0.0);
  col.r = smoothstep(0.3, 0.95, barR) * 0.9 + stream * 1.2;
  col.g = smoothstep(0.3, 0.95, barG) * 0.4 + stream * 0.3;
  col.b = smoothstep(0.3, 0.95, barB) * 1.0 + stream * 1.4;

  float scanline = sin(gl_FragCoord.y * 1.2 + cycle * 10.0) * 0.15 + 0.85;
  col *= scanline * streamGlow;

  if (hueShift > 0.01) {
    col = hsv2rgb(vec3(fract(hueShift + 0.6), 0.9, max(col.r, max(col.g, col.b))));
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
