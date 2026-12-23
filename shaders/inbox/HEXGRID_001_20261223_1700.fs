/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal grid with propagating energy waves on pure black.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 18.0
    },
    {
      "NAME": "uEdgeWidth",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.01,
      "MAX": 0.12
    },
    {
      "NAME": "uWaveMode",
      "TYPE": "float",
      "DEFAULT": 0.5,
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 st = uv * uScale;
  vec2 p1 = mod(st, 1.0) - 0.5;
  vec2 p2 = mod(st + 0.5, 1.0) - 0.5;
  float hex1 = max(dot(abs(p1), normalize(vec2(1.0, 1.73205))), abs(p1.x));
  float hex2 = max(dot(abs(p2), normalize(vec2(1.0, 1.73205))), abs(p2.x));
  float hdist = min(hex1, hex2);
  
  float wave = sin(length(uv) * 10.0 - t * 4.0 + uWaveMode * 6.283) * 0.5 + 0.5;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float border = smoothstep(uEdgeWidth, uEdgeWidth - 0.02, hdist);
  vec3 col = vec3(0.0, 0.8, 1.0) * border * (wave + audioBoost * 1.5);
  col += vec3(1.0, 0.0, 0.8) * border * smoothstep(0.4, 0.5, wave);
  
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
