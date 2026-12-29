/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings with center logo safe zone and 3-band audio reactivity.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["POLARWAVE", "Overlay", "Audio"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float bass = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    
    vec3 col = vec3(0.0);
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float radiusTarget = 0.45 + fi * 0.08;
        
        float audioMod = (i < 2) ? bass : ((i < 4) ? mid : high);
        float wave = sin(theta * uHarmonic + t * 3.0 + fi) * (uWaveAmp + audioMod * 0.1);
        
        float dist = abs(r - (radiusTarget + wave));
        float ring = smoothstep(0.015, 0.002, dist);
        
        vec3 ringCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), fi / 5.0);
        ringCol += vec3(1.0) * audioMod;
        
        col += ringCol * ring * uGlov;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        alpha *= smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, r);
    }
    
    gl_FragColor = vec4(col, alpha);
}
