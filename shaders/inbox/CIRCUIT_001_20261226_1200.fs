/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetrical procedural PCB circuit trace network maps intricate pathways across a pitch-black field, illuminated by rhythmic traveling packets of electrical data.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uTraceDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 6.0,
      "MAX": 24.0
    },
    {
      "NAME": "uPacketRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = abs(uv) * uTraceDensity;
  vec2 grid = fract(p) - 0.5;
  
  float trace = min(abs(grid.x), abs(grid.y));
  float traceMask = smoothstep(0.08, 0.02, trace);
  
  float cellHash = fract(sin(dot(floor(p), vec2(12.9898, 78.233))) * 43758.5453);
  float packet = step(0.8, sin(cellHash * 10.0 + t * uPacketRate));
  
  vec3 col = vec3(0.0, 0.8, 0.9) * traceMask;
  col += vec3(1.0, 0.2, 0.8) * traceMask * packet * (1.0 + audioKick * 2.5);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
