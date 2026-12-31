/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings pulse with multi-band audio reactivity around a central void.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 1.5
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
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "uWaveAmp",
      "TYPE": "float",
      "DEFAULT": 0.08,
      "MIN": 0.0,
      "MAX": 0.2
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
    uv *= uScale;
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float bassMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    float midMod = pow(clamp(audioMed, 0.0, 1.0), 2.5);
    float highMod = pow(clamp(audioHigh, 0.0, 1.0), 2.5);
    
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float baseR = uCenterGap + fi * 0.12;
        float audioEnergy = (i < 2) ? bassMod : ((i < 4) ? midMod : highMod);
        float wave = baseR + uWaveAmp * sin(uHarmonic * theta + t + fi) * (1.0 + audioEnergy * 2.0);
        
        float ringDist = abs(r - wave);
        float intensity = smoothstep(0.015, 0.0, ringDist);
        
        vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.1, 0.8), fi / 5.0);
        col += ringCol * intensity * uGlow;
    }
    
    col *= smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
