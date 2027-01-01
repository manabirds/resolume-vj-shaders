/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing multi-petaled polar lotus mandala blooms in neon hues against absolute pitch black, leaving a wide open center.",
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
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  vec3 col = vec3(0.0);
  float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float radiusBase = 0.35 + audioMod * 0.1;
  
  for (int i = 0; i < 5; i++) {
    if (float(i) < uLayers) {
      float signDir = (mod(float(i), 2.0) == 0.0) ? 1.0 : -1.0;
      float layerTheta = theta + t * signDir * 0.2;
      float rose = radiusBase * abs(cos(uPetals * layerTheta));
      float dist = abs(r - rose);
      float intensity = uGlow / (dist * dist + 0.001);
      
      vec3 layerCol = 0.5 + 0.5 * cos(float(i) * 1.2 + vec3(0.0, 2.0, 4.0) + t);
      col += layerCol * intensity;
    }
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
