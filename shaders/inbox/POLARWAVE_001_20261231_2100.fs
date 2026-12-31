/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Modulated frequency waveforms ripple along concentric circular tracks surrounding a strictly preserved center void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        float radiusTarget = uCenterGap + 0.05 + fi * 0.05;
        float wave = sin(theta * uHarmonic + t * (1.0 + fi * 0.2)) * uWaveAmp;
        
        float audioFactor = (i < 2) ? aLow : ((i < 4) ? aMid : aHigh);
        wave *= (1.0 + audioFactor * 3.0);
        
        float dist = abs(r - (radiusTarget + wave));
        float ring = 0.002 / (dist + 0.001);
        
        vec3 ringCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.9, 0.2, 0.9), fi / 5.0);
        col += ringCol * ring;
    }
    
    float edgeFade = smoothstep(uCenterGap, uCenterGap + 0.1, r);
    col *= edgeFade;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float clip = smoothstep(0.02, 0.08, luma);
    col *= clip;
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
