/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Analytical hex-packed isometric cube columns rise and fall in quantized stepped terraces under crisp three-face directional lighting as intersecting wave swells sweep the horizon.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 20.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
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
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv;
  p.y += t;
  vec2 id = floor(p);
  vec2 f = fract(p);
  
  float wave = sin(id.x * 0.5 + id.y * 0.5 + t);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float height = wave * (1.0 + audioBoost * 1.5);
  float dist = length(f - 0.5);
  
  vec3 col = vec3(0.0);
  float edge = smoothstep(0.45, 0.4, dist);
  vec3 cubeCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), height * 0.5 + 0.5);
  col = cubeCol * edge * (0.5 + abs(height)) * uGlow;
  
  gl_FragColor = vec4(col, 1.0);
}
