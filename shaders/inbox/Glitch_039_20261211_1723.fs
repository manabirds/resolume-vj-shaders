/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "streamDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 60.0 },
    { "NAME": "chromaShift", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "streamColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.6, 1.0] },
    { "NAME": "glitchColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.4, 1.0] }
  ]
}*/
float hash1(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.25 + phase) * 6.2831853;

  float colIndex = floor(uv.x * streamDensity);
  float rnd = hash1(colIndex + 42.0);
  float streamY = fract(uv.y * 1.5 + (sin(t) * 0.5 + 0.5) * 4.0 * (rnd + 0.5) + rnd);
  float block = step(0.65, streamY) * smoothstep(0.0, 0.1, abs(fract(uv.x * streamDensity) - 0.5));

  float slice = floor(gl_FragCoord.y * 0.05);
  float glitchTrigger = step(0.88, sin(slice * 88.0 + t * 4.0));
  float shiftX = sin(slice * 14.0 + t) * chromaShift * glitchTrigger * (1.0 + audioBass * 1.2);

  float rVal = block * (1.0 + shiftX * 8.0);
  float gVal = block;
  float bVal = block * (1.0 - shiftX * 8.0);

  vec3 col = vec3(0.0);
  col += streamColor.rgb * vec3(rVal, gVal, bVal);
  col += glitchColor.rgb * glitchTrigger * smoothstep(0.4, 0.5, streamY) * 1.5;

  float scanline = sin(gl_FragCoord.y * 1.5) * 0.15 + 0.85;
  col *= scanline * glowIntensity;
  col = col / (1.0 + col * 0.5);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
