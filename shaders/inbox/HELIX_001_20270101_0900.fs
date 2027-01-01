/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Twin perspective-foreshortened helix ribbons wind diagonally across deep darkness, bridged by depth-sorted glowing rungs that ignite sequentially along the rotating torsion axis.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float audioPulse = shapeAudio(uAudioMid) * 0.5;
  
  vec2 p = vec2(
    uv.x * 0.707 - uv.y * 0.707,
    uv.x * 0.707 + uv.y * 0.707
  );
  
  if (abs(p.x) > 1.2 || abs(uv.x) < 0.25 && abs(uv.y) < 0.25) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float y1 = sin(p.x * uTwist + t);
  float y2 = -y1;
  float depth = cos(p.x * uTwist + t);
  
  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);
  
  float strand1 = uGlow / max(d1, 0.001) * (0.5 + 0.5 * depth);
  float strand2 = uGlow / max(d2, 0.001) * (0.5 - 0.5 * depth);
  
  float rungMask = step(0.85, fract(p.x * uRungFreq * 0.1 + t * 0.2));
  float rung = smoothstep(0.05, 0.0, abs(p.y - mix(y1, y2, 0.5))) * rungMask * (1.0 + audioPulse);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.7, 1.0) * strand1;
  col += vec3(0.8, 0.2, 1.0) * strand2;
  col += vec3(0.9, 0.95, 1.0) * rung * 2.0;
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  col = col / (1.0 + col);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
