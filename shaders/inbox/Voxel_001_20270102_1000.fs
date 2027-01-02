/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An expansive isometric matrix of crisp three-tone architectural voxels rolls seamlessly edge to edge as intersecting acoustic wave trains lift shimmering cube columns in synchronized geometric relief.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "uWaveHeight",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  p.y += t * 0.5;
  
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  
  float wave = sin(id.x * 0.5 + t) * cos(id.y * 0.5 + t) * uWaveHeight;
  float height = wave + 0.5;
  
  float box = max(abs(f.x), abs(f.y));
  float face = smoothstep(0.45, 0.48, box);
  
  vec3 col = vec3(0.05, 0.1, 0.2);
  vec3 cubeCol = mix(vec3(0.0, 0.8, 0.9), vec3(0.9, 0.2, 0.8), height);
  
  col = mix(col, cubeCol * uGlow, face);
  col += vec3(1.0) * (1.0 - smoothstep(0.48, 0.5, box));
  
  gl_FragColor = vec4(col, 1.0);
}
