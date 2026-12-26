/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "A symmetrical network of crisp chamfered PCB traces and circular via pads lights up with clock-synchronized traveling data pulses etched across a pure pitch-black background. [Layer3 / Blend: Add or Screen]",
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
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uTraceDensity",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "uPacketRate",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uCenterDim",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 0.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv = abs(uv);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 grid = fract(uv * uScale) - 0.5;
  float d = min(abs(grid.x), abs(grid.y));
  float trace = 1.0 - smoothstep(0.0, 0.08, d);
  
  float cellId = floor(uv.x * uScale) + floor(uv.y * uScale);
  float packet = step(0.7, fract(cellId * 0.123 + t * uPacketRate));
  
  vec3 col = vec3(0.0, 0.8, 1.0) * trace * uGlow;
  col += vec3(1.0, 0.2, 0.9) * packet * trace * (1.0 + uAudioLow * 2.0);
  
  col = acesApprox(col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col * alpha, alpha);
}
