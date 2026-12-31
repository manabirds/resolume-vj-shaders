/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A central energy sphere fires jagged fractal lightning arcs outward toward the frame perimeter in violent stochastic high-voltage discharges.",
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 10; i++) {
    if (float(i) < uArcCount) {
      float fi = float(i);
      float angleOffset = fi * 0.6283185 + sin(t + fi) * 0.2;
      float dTheta = abs(mod(theta - angleOffset + 3.14159, 6.2831853) - 3.14159);
      
      float noise = sin(r * (10.0 + fi * 2.0) - t * 3.0 + fi * 1.5) * uTurbulence;
      float spark = smoothstep(0.08, 0.0, dTheta + abs(noise) * 0.1) / max(r, 0.1);
      
      col += vec3(0.1, 0.6, 1.0) * spark * (0.5 + audioH);
      col += vec3(0.5, 0.1, 0.9) * spark * 0.5;
    }
  }
  
  // Core sphere glow
  float core = smoothstep(0.25, 0.0, r);
  col += vec3(0.8, 0.9, 1.0) * core * (2.0 + audioH * 3.0);
  
  // Outer falloff
  col *= smoothstep(uRadius, 0.1, r);
  
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
