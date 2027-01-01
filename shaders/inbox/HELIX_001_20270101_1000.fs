/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin vertical double-helix spires flank a wide pitch-black center stage, woven from pseudo-3D sine-braided strands whose glowing cross-bridges flicker sequentially as traveling torsional phase packets ascend.",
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
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

  // Flanking columns
  float fx = abs(uv.x) - 0.4;
  if (abs(fx) > 0.2) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float y1 = sin(uv.y * uTwist + t);
  float y2 = -y1;

  float d1 = abs(fx - y1 * 0.1);
  float d2 = abs(fx - y2 * 0.1);

  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.8, 1.0) * smoothstep(uGlow, 0.0, d1) * (1.0 + audioBoost);
  col += vec3(0.2, 1.0, 0.6) * smoothstep(uGlow, 0.0, d2) * (1.0 + audioBoost);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  if (luma < 0.02) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
