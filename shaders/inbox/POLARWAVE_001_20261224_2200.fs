/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Polar Oscilloscope Standing-Wave Rings. [Layer3 / Blend: Add or Screen]",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["POLARWAVE", "Source"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "uHarmonic",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 20.0
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.0,
      "MAX": 0.25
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
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float aLow = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(audioHigh + uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float baseR = 0.45 + fi * 0.08;
        float audioMod = (i < 2) ? aLow : ((i < 4) ? aMid : aHigh);
        float wave = sin(theta * uHarmonic + tCircle.x * 6.28 + fi) * (uWaveAmp + audioMod * 0.1);
        float targetR = baseR + wave;
        
        float ring = smoothstep(0.012, 0.0, abs(r - targetR));
        
        vec3 ringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / 5.0);
        ringCol += vec3(1.0) * aHigh * 0.5;
        col += ring * ringCol * uGlow;
    }
    
    float safeMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    col *= safeMask;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
