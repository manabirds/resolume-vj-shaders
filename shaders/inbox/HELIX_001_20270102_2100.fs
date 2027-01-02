/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin crystalline ribbons twist upward in a continuous rotational ascent, linked by shimmering energy rungs.",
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float y1 = sin(uv.y * uTwist + t);
  float y2 = -y1;
  float depth1 = cos(uv.y * uTwist + t);
  float depth2 = cos(uv.y * uTwist + t + 3.14159265);
  
  float d1 = abs(uv.x - y1 * 0.35);
  float d2 = abs(uv.x - y2 * 0.35);
  
  float strand1 = smoothstep(uGlow, 0.0, d1) * (0.6 + 0.4 * depth1);
  float strand2 = smoothstep(uGlow, 0.0, d2) * (0.6 + 0.4 * depth2);
  
  float rungPhase = fract(uv.y * uRungFreq * 0.2 + t * 0.5);
  float rung = step(0.85, rungPhase) * step(min(y1, y2) * 0.35, uv.x) * step(uv.x, max(y1, y2) * 0.35);
  
  vec3 col = vec3(0.0, 0.8, 1.0) * strand1 + vec3(0.0, 1.0, 0.5) * strand2;
  col += vec3(1.0, 1.0, 1.0) * rung * (1.5 + audio * 2.0);
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
