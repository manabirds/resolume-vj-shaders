/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin glowing helical strands spiral diagonally across deep pitch blackness, linked by depth-shaded cross-bridge rungs that brighten sequentially as the twisted structure steadily rotates.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 3.5
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 3.2,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uRungFreq",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.014,
      "MIN": 0.004,
      "MAX": 0.04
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float c = cos(0.785398);
  float s = sin(0.785398);
  mat2 rot = mat2(c, -s, s, c);
  vec2 p = rot * uv;
  
  float phase = t;
  float y1 = sin(p.x * uTwist + phase);
  float y2 = -y1;
  float depth1 = cos(p.x * uTwist + phase);
  float depth2 = -depth1;
  
  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);
  
  float strand1 = uGlow / max(d1, 0.001) * (0.5 + 0.5 * depth1);
  float strand2 = uGlow / max(d2, 0.001) * (0.5 + 0.5 * depth2);
  
  float rungCell = fract(p.x * uRungFreq + phase * 0.5);
  float rungMask = step(0.85, rungCell) * step(p.y, max(y1, y2)) * step(min(y1, y2), p.y);
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float rung = rungMask * (1.2 + 2.0 * audioMod);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * strand1 + vec3(0.0, 1.0, 0.6) * strand2 + vec3(1.0, 1.0, 1.0) * rung;
  col = col / (1.0 + col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float sideMask = smoothstep(1.15, 0.75, abs(uv.x));
  col *= sideMask;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
