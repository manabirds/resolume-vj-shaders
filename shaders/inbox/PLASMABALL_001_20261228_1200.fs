/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A central energy sphere emits jagged, branching lightning arcs that whip outward toward the edges of the frame.",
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
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  const int MAX_ARCS = 10;
  for (int i = 0; i < MAX_ARCS; i++) {
    if (float(i) < uArcCount) {
      float angleOffset = float(i) * 0.628 + sin(t + float(i)) * 0.2 * uTurbulence;
      float arc = abs(mod(theta - angleOffset, 6.28318) - 3.14159);
      float bolt = smoothstep(0.05 * uTurbulence, 0.0, arc) * smoothstep(uRadius, 0.0, r);
      vec3 plasmaCol = mix(vec3(0.2, 0.6, 1.0), vec3(0.8, 0.2, 1.0), fract(float(i) * 0.3));
      col += plasmaCol * bolt * (1.0 + audioBoost * 2.0);
    }
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
