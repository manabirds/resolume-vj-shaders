/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings with 3-band FFT response.",
  "TYPE": "SOURCE",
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioL = shapeAudio(uAudioLow);
    float audioM = shapeAudio(uAudioMid);
    float audioH = shapeAudio(uAudioHigh);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yPos = (fi / uStrings - 0.5) * 0.8;
        
        float audioWeight = (i < 5) ? audioL : ((i < 11) ? audioM : audioH);
        float wave = sin(3.14159 * uHarmonics * uv.x + t) * sin(t) * uAmplitude * (1.0 + audioWeight * 2.0);
        
        float d = abs(uv.y - (yPos + wave));
        float line = smoothstep(0.005, 0.0, d);
        
        vec3 stringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi / 16.0);
        col += stringCol * line * 1.5;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (col + vec3(1.0));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
