/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with architectural waves and neon edges.",
  "CATEGORIES": ["Voxel", "Visual"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gridSize",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 20.0
    },
    {
      "NAME": "waveHeight",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  vec2 p = uv * gridSize;
  
  vec2 f = fract(p) - 0.5;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float h = sin(floor(p.x) + floor(p.y) + t) * waveHeight * (1.0 + audioBoost);
  
  float cube = smoothstep(0.4, 0.35, max(abs(f.x), abs(f.y))) * (h + 1.0);
  vec3 col = vec3(0.0, 0.9, 1.0) * cube;
  
  gl_FragColor = vec4(col, 1.0);
}
