/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar oscilloscope standing-wave rings with center logo safe zone and 3-band audio reactivity.", "CATEGORIES": [ "POLARWAVE", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.4 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    
    float aLow = shapeAudio(uAudioLow);
    float aMid = shapeAudio(uAudioMid);
    float aHigh = shapeAudio(uAudioHigh);
    
    const int NUM_RINGS = 6;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float baseR = 0.45 + fi * 0.12;
        float audioMod = (i < 2) ? aLow * 0.15 : ((i < 4) ? aMid * 0.15 : aHigh * 0.15);
        float wave = sin(uHarmonic * theta + t * (1.0 + fi * 0.2)) * (uWaveAmp + audioMod);
        float ringDist = abs(r - (baseR + wave));
        float aa = fwidth(ringDist);
        float intensity = smoothstep(0.015 + aa, 0.0, ringDist) * uGlow;
        
        vec3 ringCol = vec3(0.1, 0.8, 1.0);
        if (i >= 2 && i < 4) ringCol = vec3(0.0, 0.4, 1.0);
        if (i >= 4) ringCol = vec3(0.9, 0.1, 0.8);
        if (fi == 0.0) ringCol = vec3(1.0);
        
        col += ringCol * intensity;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
