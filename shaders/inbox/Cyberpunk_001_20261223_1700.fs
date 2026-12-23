/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "High-speed 3D perspective neon tunnel of glowing gates rushing toward camera.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGateDensity",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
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
  float t = mod(TIME * uSpeed, 8.0);
  vec2 st = uv / (abs(uv.y) + 0.2);
  
  float z = fract(1.0 / (abs(uv.y) + 0.05) - t * 0.5);
  float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  float gate = abs(max(abs(uv.x), abs(uv.y)) * uGateDensity - z * 10.0);
  float line = smoothstep(0.1, 0.0, gate);
  
  vec3 col = mix(vec3(1.0, 0.0, 0.5), vec3(0.0, 0.9, 1.0), z);
  col *= line * (1.0 / (z + 0.2)) * (1.0 + audioBoost);
  
  gl_FragColor = vec4(col, 1.0);
}
