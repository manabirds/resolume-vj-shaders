/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Symmetrical forty-five-degree chamfered PCB copper traces and circular via pads light up sequentially as clock-synchronized data packet pulses race outward over pitch black. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uTraceDensity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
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
      "MAX": 1.0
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float audioBoost = shapeAudio(uAudioLow) * 2.0;

  vec2 p = abs(uv) * uScale;
  vec2 cellId = floor(p);
  vec2 cellF = fract(p) - 0.5;
  
  float trace = min(abs(cellF.x), abs(cellF.y));
  float traceMask = smoothstep(0.1, 0.05, trace);
  
  float cellHash = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453);
  float packet = step(0.7, sin(cellHash * 10.0 + t * uPacketRate));
  
  vec3 copperCyan = vec3(0.0, 0.9, 1.0);
  vec3 pulseWhite = vec3(1.0);
  
  vec3 col = copperCyan * traceMask * uGlow;
  col += pulseWhite * traceMask * packet * (1.0 + audioBoost);
  
  float centerMask = smoothstep(uCenterDim, uCenterDim + 0.3, length(uv));
  col *= centerMask;

  col = acesApprox(col);
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, lum);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
