/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-rotating rational rose-curve ribbons braid symmetrical lotus petals across layered polar tiers, sparking bright nodal crossings while leaving the center core cleanly open.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  if (r < 0.25) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float audioPulse = shapeAudio(uAudioLow) * 0.2;
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 5; i++) {
    if (float(i) >= uLayers) continue;
    float fi = float(i);
    float dir = (mod(fi, 2.0) == 0.0) ? 1.0 : -1.0;
    float rotTh = th + t * dir * 0.2 + fi * 0.15;
    
    float roseR = 0.35 + fi * 0.08 + audioPulse;
    float targetR = roseR * abs(cos(uPetals * rotTh));
    float dist = abs(r - targetR);
    
    float intensity = uGlow / max(dist, 0.001);
    vec3 layerCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.3, 0.8), fi / 4.0);
    col += layerCol * intensity;
  }
  
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  alpha *= smoothstep(0.02, 0.08, luma);
  
  gl_FragColor = vec4(col, alpha);
}
