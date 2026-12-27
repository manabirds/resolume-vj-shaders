/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings vibrate across horizontal tiers on a pure pitch-black background driven by multi-band audio reactivity.",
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
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ],
  "PASSES": []
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  for (int i = 0; i < 16; i++) {
    if (float(i) >= uStrings) continue;
    float yOffset = (float(i) / (uStrings - 1.0) - 0.5) * 0.8;
    float freq = 1.0 + float(i) * 0.5;
    float wave = sin(uv.x * 3.14159 * freq + t * freq) * uAmplitude * (1.0 + audioBoost * 2.0);
    
    float d = abs(uv.y - (yOffset + wave));
    float filament = smoothstep(0.01, 0.0, d);
    
    vec3 strandColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), float(i) / 16.0);
    col += strandColor * filament;
  }
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
