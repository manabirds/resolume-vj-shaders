/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Intertwined double-helix glowing strands spiral upward through simulated 3D depth, bridged by luminous transverse energy pulses.",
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
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audioBoost = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
  
  vec2 p = uv;
  float y1 = sin(p.y * uTwist + t);
  float y2 = -y1;
  
  float d1 = abs(p.x - y1 * 0.3);
  float d2 = abs(p.x - y2 * 0.3);
  
  float strand1 = smoothstep(uGlow, 0.0, d1);
  float strand2 = smoothstep(uGlow, 0.0, d2);
  
  float rungs = step(0.85, abs(fract(p.y * uRungFreq + t * 0.5) - 0.5) * 2.0);
  float rungMask = step(abs(p.x), abs(y1 * 0.3)) * rungs;
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.9, 1.0) * strand1 * (1.0 + audioBoost);
  col += vec3(0.0, 1.0, 0.5) * strand2 * (1.0 + audioBoost);
  col += vec3(1.0, 1.0, 1.0) * rungMask * 0.8 * (1.0 + audioBoost);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.15, 0.75, abs(uv.x));
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
