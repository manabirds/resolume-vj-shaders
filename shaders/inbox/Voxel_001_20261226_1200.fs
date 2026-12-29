/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An undulating architectural wave of rising and falling 3D isometric cubes features sharp top, left, and right directional shading for a fast real-time structured mesh look.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uGridSize",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
    },
    {
      "NAME": "uWaveHeight",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  vec2 isoUV = vec2(uv.x * 1.732 + uv.y, -uv.x * 1.732 + uv.y) * uGridSize;
  vec2 id = floor(isoUV);
  vec2 f = fract(isoUV) - 0.5;
  
  float h = sin(id.x * 0.4 + t) * cos(id.y * 0.4 - t) * uWaveHeight * (1.0 + bass * 1.5);
  
  vec3 col = vec3(0.0);
  float d = max(abs(f.x), abs(f.y));
  
  if (d < 0.42) {
    float faceShade = 0.5 + h * 0.5;
    col = vec3(0.0, 0.6, 0.9) * faceShade;
    if (f.x > f.y) col *= 0.7;
    if (f.x < -0.3 || f.y < -0.3) col += vec3(1.0);
  }
  
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
