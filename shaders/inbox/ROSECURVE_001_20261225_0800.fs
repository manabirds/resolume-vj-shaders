/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing polar rose-curve lotus mandala with multi-layer rotation.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uPetals",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uLayers",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.008,
      "MIN": 0.002,
      "MAX": 0.025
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
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float acc = 0.0;
  for (int i = 0; i < 5; i++) {
    if (float(i) < uLayers) {
      float rot = t * (float(i) % 2.0 == 0.0 ? 1.0 : -1.0);
      float roseRadius = 0.45 * abs(cos(uPetals * (theta + rot)));
      float d = abs(r - roseRadius);
      acc += uGlow / (d + 0.001);
    }
  }
  
  vec3 col = vec3(1.0, 0.2, 0.8) * acc * 0.6 + vec3(0.0, 0.9, 1.0) * acc * 0.4;
  col *= (1.0 + audioPulse * 1.5);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
