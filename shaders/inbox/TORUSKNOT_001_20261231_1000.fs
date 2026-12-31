/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sculpted 3D parametric torus knot neon tube tumbles smoothly inside open black space while bright longitudinal energy pulses chase each other through overlapping braided loops.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uKnotP",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uKnotQ",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 9.0
    },
    {
      "NAME": "uTubeRadius",
      "TYPE": "float",
      "DEFAULT": 0.015,
      "MIN": 0.005,
      "MAX": 0.04
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.4,
      "MAX": 1.6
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
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  uv *= uScale;
  float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  float minDist = 10.0;
  float sampleParam = 0.0;
  
  for (int i = 0; i < 40; i++) {
    float phi = float(i) * (6.2831853 / 40.0);
    float r = 0.4 + 0.1 * cos(uKnotQ * phi + t);
    float x = r * cos(uKnotP * phi);
    float y = r * sin(uKnotP * phi);
    float z = 0.15 * sin(uKnotQ * phi);
    
    // Rotate in 3D
    float c = cos(t * 0.5), s = sin(t * 0.5);
    vec3 p3 = vec3(x * c - z * s, y, x * s + z * c);
    
    vec2 knot2d = p3.xy / (1.5 + p3.z);
    float d = length(uv - knot2d);
    if (d < minDist) {
      minDist = d;
      sampleParam = phi;
    }
  }
  
  float tube = smoothstep(uTubeRadius + audioMid * 0.01, 0.0, minDist);
  float pulse = abs(sin(sampleParam * 4.0 - t * 4.0));
  
  col = vec3(0.0, 0.8, 1.0) * tube * (1.0 + pulse * 2.0);
  col += vec3(0.9, 0.2, 1.0) * smoothstep(uTubeRadius * 0.5, 0.0, minDist);
  
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
