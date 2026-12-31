/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A glowing honeycomb hexagonal grid pulses with expanding energy waves that ripple outward across structural lattice boundaries.",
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
  uv *= uScale;
  
  vec2 p = vec2(uv.x * 1.1547, uv.y + uv.x * 0.57735);
  vec2 h = fract(p) - 0.5;
  vec2 id = floor(p);
  float hexDist = max(dot(abs(h), normalize(vec2(1.0, 1.73205))), abs(h.x));
  
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float wave = sin(length(uv) * 2.0 - t * 3.0 + uWaveMode * 6.28) * 0.5 + 0.5;
  
  float edge = smoothstep(uEdgeWidth, uEdgeWidth - 0.02, hexDist);
  float luma = edge * (wave + audioBoost * 1.5);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * luma * 1.3;
  col += vec3(0.8, 0.1, 0.6) * edge * (1.0 - wave);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
