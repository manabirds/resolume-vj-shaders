/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Jagged electric lightning arcs branch outward from a glowing central electrode sphere.",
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
  float t = mod(TIME * uSpeed, 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  
  float audioBoost = 1.0 + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.0;
  
  for (int i = 0; i < 10; i++) {
    if (float(i) >= uArcCount) continue;
    float fi = float(i);
    float targetAngle = fi * (6.28318 / uArcCount) + sin(t + fi) * 0.5;
    float angleDiff = abs(mod(theta - targetAngle + 3.14159, 6.28318) - 3.14159);
    
    float arcDist = angleDiff * r + 0.05 * sin(r * 15.0 - t * 4.0 + fi * uTurbulence);
    col += vec3(0.0, 0.6, 1.0) * (0.002 / (abs(arcDist) + 0.002)) * audioBoost;
  }
  
  // Central electrode
  col += vec3(0.8, 0.9, 1.0) * (0.05 / (r + 0.02));
  col *= smoothstep(uRadius, uRadius - 0.3, r);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
