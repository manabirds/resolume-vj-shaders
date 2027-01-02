/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate interlocking web of golden star-polygon wireframes frames a wide central negative space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.012,
      "MIN": 0.003,
      "MAX": 0.03
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.35,
      "MAX": 0.7
    },
    {
      "NAME": "uVertices",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 4.0,
      "MAX": 12.0
    },
    {
      "NAME": "uChordStep",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.2;
  
  float poly = cos(a * floor(uVertices));
  float lattice = abs(r - (0.3 + 0.1 * poly));
  float mask = step(uCenterGap, r) * smoothstep(uGlow, 0.0, lattice);
  
  vec3 col = mix(vec3(1.0, 0.9, 0.5), vec3(0.0, 0.9, 1.0), poly * 0.5 + 0.5);
  col *= mask * uScale * (1.0 + audio * 1.5);
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
