/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field overlay.",
  "TYPE": "SOURCE",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uGridScale",
      "TYPE": "float",
      "DEFAULT": 36.0,
      "MIN": 16.0,
      "MAX": 72.0
    },
    {
      "NAME": "uWaveFreq",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDotContrast",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.4,
      "MAX": 2.5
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec2 gridUV = uv * uGridScale;
    vec2 cellID = floor(gridUV);
    vec2 cellUV = fract(gridUV) - 0.5;
    
    float kick = shapeAudio(uAudioLow);
    float wave = 0.5 + 0.5 * sin(length(cellID) * uWaveFreq * 0.1 - t);
    float amp = pow(wave, uDotContrast) * (1.0 + kick);
    
    float d = length(cellUV);
    float dotMask = smoothstep(amp * 0.45, amp * 0.45 - 0.05, d);
    
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.2, 0.8), amp) * dotMask;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (col + vec3(1.0));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
