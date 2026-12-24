/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain without font textures.",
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
  float t = mod(TIME * uSpeed, 10.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 st = uv * vec2(uColumns, uColumns * 0.5);
  float colId = floor(st.x);
  float speedHash = fract(sin(colId * 12.9898) * 43758.5453);
  float dropPos = fract(t * (0.5 + speedHash * 1.5));
  
  float yDist = fract(st.y * 0.1 + dropPos);
  float trail = smoothstep(uTailLength, 0.0, yDist);
  float head = smoothstep(0.05, 0.0, abs(yDist - 0.02));
  
  vec3 col = vec3(0.0, 0.8, 0.4) * trail;
  col += vec3(1.0, 1.0, 1.0) * head * (1.0 + audioBoost * 2.0);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
