/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with jagged electric arcs and turbulence.",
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
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  if (r > uRadius) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float audioPulse = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  float arcs = 0.0;
  for (int i = 0; i < 10; i++) {
    if (float(i) < uArcCount) {
      float angleOffset = float(i) * (6.2831853 / uArcCount);
      float noise = sin(theta * 6.0 + t * 3.0 + angleOffset) * uTurbulence;
      float d = abs(theta - angleOffset + noise * 0.2);
      arcs += 0.005 / (d + 0.001) * (r / uRadius);
    }
  }
  
  vec3 col = vec3(0.0, 0.9, 1.0) * arcs + vec3(0.5, 0.0, 1.0) * arcs * 0.5;
  col *= (1.0 + audioPulse * 3.0);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
