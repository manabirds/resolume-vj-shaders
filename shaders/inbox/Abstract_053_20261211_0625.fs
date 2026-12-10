/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "colorBands", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * corePulse * 0.4 + audioBass * 0.4;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Dynamic Log-Polar Vortex Warp
  float spiral = a + log(r + 0.001) * swirlTwist - loopT;
  float wave = sin(spiral * 2.0 + sin(r * 8.0 - loopT));

  // Psychedelic Aurora Color Palette
  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float band = sin(spiral * colorBands + fi * 2.0943951) * 0.5 + 0.5;
    band = pow(band, 4.0);
    vec3 bandCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + spiral + fi + hueShift * 6.2831853);
    col += bandCol * band * glowIntensity;
  }

  // Energetic Plasma Strands
  float strand = 0.015 / (abs(wave) + 0.02);
  col += vec3(0.9, 0.95, 1.0) * strand * 0.3 * (1.0 + beat);

  // Center Vortex Singularity Bloom
  float singularity = 0.03 / (r + 0.05);
  col += vec3(0.8, 0.4, 1.0) * singularity * (1.0 + beat);

  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
