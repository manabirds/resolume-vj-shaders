/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Heavy architectural Techno and Industrial VJ visual with 2.5D SDF normal lighting.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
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
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  vec2 grid = abs(fract(uv * uScale + vec2(0.0, t * 0.5)) - 0.5);
  float d = min(grid.x, grid.y);
  
  float audioPulse = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
  
  float structure = smoothstep(0.05, 0.02, d);
  vec3 metal = vec3(0.15, 0.18, 0.22) + vec3(0.1, 0.1, 0.1) * sin(uv.x * 20.0);
  
  vec3 col = metal * (1.0 - structure * 0.7);
  vec3 laser = vec3(1.0, 0.1, 0.2) * structure * (1.0 + audioPulse * 2.0);
  
  col += laser;
  
  gl_FragColor = vec4(col, 1.0);
}
