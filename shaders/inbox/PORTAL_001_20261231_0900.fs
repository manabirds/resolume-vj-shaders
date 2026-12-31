/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Successive luminous polygonal mirror frames twist progressively inward inside a stark black border, telescoping into an exponentially receding infinity shaft.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSides",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": -1.5,
      "MAX": 1.5
    },
    {
      "NAME": "uFrameWidth",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uAudioLow",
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
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float scale = exp(-fract(fi / 12.0 - t * 0.1) * 3.0);
    
    float ang = atan(uv.y, uv.x) + fi * uTwist + t;
    float r = length(uv) / scale;
    
    float an = ang * 0.5;
    float sector = 6.2831853 / uSides;
    float d = cos(floor(0.5 + an / sector) * sector - an) * r;
    
    float frame = smoothstep(uFrameWidth, 0.0, abs(d - 0.5));
    vec3 frameCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi / 12.0);
    col += frameCol * frame * scale * (1.0 + 2.0 * audioBoost);
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
