/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Cascading columns of high-speed digital pixel fragments fall vertically down the outer edges of a pitch-black canvas.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uColumns",
      "TYPE": "float",
      "DEFAULT": 48.0,
      "MIN": 16.0,
      "MAX": 96.0
    },
    {
      "NAME": "uTailLength",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.1,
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float audioHighShaped = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float colId = floor((uv.x + 0.5) * uColumns);
  float hash = fract(sin(colId * 12.9898) * 43758.5453);
  
  if (hash > uDensity) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float speedFactor = 1.0 + hash * 2.0;
  float yPos = fract(-uv.y * 0.5 + loopProgress * speedFactor + hash * 7.0);
  float cellY = floor(uv.y * 24.0);
  float cellHash = fract(sin(colId * 31.7 + cellY * 73.1) * 19.19);

  float tail = uTailLength;
  float headPos = 1.0 - yPos;
  float intensity = 0.0;

  if (headPos >= 0.0 && headPos < tail) {
    float dist = headPos / tail;
    intensity = pow(1.0 - dist, 2.0) * (0.8 + 0.6 * audioHighShaped);
    if (cellHash > 0.4) intensity *= cellHash;
  }

  float leadSpark = smoothstep(0.02, 0.0, abs(headPos));
  intensity += leadSpark * (1.5 + 2.0 * audioHighShaped);

  vec3 col = mix(vec3(0.0, 0.7, 0.4), vec3(0.8, 1.0, 1.0), leadSpark) * intensity;
  col = max(col - 0.02, 0.0);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
