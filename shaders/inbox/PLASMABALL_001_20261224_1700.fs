/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with jagged electric arcs",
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
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r > uRadius) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float arcs = 0.0;
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float fi = float(i);
    float arcAngle = fi * (6.2831853 / uArcCount) + sin(loopT * 6.2831853 + fi) * uTurbulence;
    float d = abs(mod(theta - arcAngle + 3.14159, 6.2831853) - 3.14159);
    arcs += smoothstep(0.1, 0.0, d) * (0.5 + 0.5 * sin(r * 10.0 - loopT * 6.2831853));
  }
  
  vec3 col = vec3(0.3, 0.8, 1.0) * arcs * (1.0 + 2.0 * audioBoost);
  col = (1.0 - exp(-col * 1.3));
  
  float luma = max(col.r, max(col.g, col.b));
  col = mix(col, vec3(0.0), smoothstep(0.02, 0.08, luma) == 0.0 ? 1.0 : 0.0);
  
  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
