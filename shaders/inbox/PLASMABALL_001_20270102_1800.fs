/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A radial plasma ball crackles with jagged electric arcs reaching outward from a central glowing electrode.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uArcCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTurbulence",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.3,
      "MAX": 1.2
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 10; i++) {
    if (float(i) < uArcCount) {
      float angleOffset = float(i) * 0.628318;
      float wave = sin(theta * 6.0 + t * 3.0 + angleOffset) * uTurbulence;
      float arc = smoothstep(0.05, 0.0, abs(fract(theta / 1.57078 + wave * 0.1) - 0.5));
      float radialFalloff = smoothstep(uRadius, 0.0, r) * (1.0 + audioBoost);
      col += vec3(0.1, 0.6, 1.0) * arc * radialFalloff;
    }
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
