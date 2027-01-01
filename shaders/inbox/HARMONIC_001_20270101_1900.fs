/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple harmonic string curves vibrate with distinct nodal points across a wide dark canvas.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uStrings",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uHarmonics",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAmplitude",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.16
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uStrings) continue;
    float fi = float(i);
    float yBase = (fi - uStrings * 0.5) * 0.05;
    float audioMod = uAmplitude;
    if (fi < 5.0) audioMod += pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.05;
    else if (fi < 11.0) audioMod += pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.05;
    else audioMod += pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.05;
    
    float wave = sin(3.14159 * uHarmonics * (uv.x + 0.5)) * sin(t * 3.0 + fi) * audioMod;
    float d = abs(uv.y - (yBase + wave));
    
    vec3 strandColor = mix(vec3(0.0, 0.9, 1.0), vec3(0.5, 0.1, 1.0), fi / max(uStrings, 1.0));
    col += strandColor * (0.003 / (d + 0.001));
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
