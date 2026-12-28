/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural columns of glowing digital blocks cascade downward in precise vertical strips against a pitch-black backdrop.",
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
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  float colId = floor((uv.x + 0.5) * uColumns);
  float h = fract(sin(colId * 12.9898) * 43758.5453);
  
  if (h < uDensity) {
    float dropSpeed = 1.5 + h * 3.0;
    float yPos = fract(uv.y * 0.5 + 0.5 - t * dropSpeed);
    float tail = smoothstep(uTailLength, 0.0, yPos);
    vec3 rainColor = mix(vec3(0.0, 1.0, 0.6), vec3(1.0, 1.0, 1.0), step(0.95, yPos));
    col += rainColor * tail * (1.0 + audioBoost * 2.0);
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
