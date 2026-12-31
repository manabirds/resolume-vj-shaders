/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp topographic elevation lines trace undulating subterranean terrain across deep margins while leaving a clear central framing sanctuary.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uLevels",
      "TYPE": "float",
      "DEFAULT": 16.0,
      "MIN": 4.0,
      "MAX": 40.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "uTilt",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 0.8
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
float noise(vec2 p) {
  return sin(p.x) * cos(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * uScale;
  p.y += uTilt * uv.x;
  p += tCircle * 0.2;
  
  float h = noise(p) * 0.5 + noise(p * 2.0) * 0.25;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float val = h * uLevels;
  float isoline = abs(fract(val) - 0.5) / max(fwidth(val), 0.0001);
  float lineMask = smoothstep(0.8, 0.0, isoline);
  
  vec3 col = vec3(0.0);
  vec3 lowCol = vec3(0.0, 0.5, 0.8);
  vec3 highCol = vec3(1.0, 0.8, 0.2);
  
  col = mix(lowCol, highCol, h + 0.5) * lineMask * (1.0 + audioBoost * 1.5);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
