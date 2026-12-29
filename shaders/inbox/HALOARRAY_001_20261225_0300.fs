/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical stack of motorized LED kinetic halo rings with DMX pixel segments.", "CATEGORIES": [ "HALOARRAY", "Overlay", "LED" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    
    const int NUM_RINGS = 7;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float yOffset = (fi - 3.0) * 0.12 + sin(t + fi) * uTiltAmp;
        vec2 p = uv - vec2(0.0, yOffset);
        p.y *= (1.0 + uTiltAmp * cos(t + fi));
        
        float r = length(p);
        float theta = atan(p.y, p.x);
        
        float ringDist = abs(r - 0.3);
        float segId = floor((theta + 3.14159) / 6.2831853 * uSegCount);
        float chase = step(0.5, fract(segId / uSegCount + t * uChaseSpeed));
        
        float ring = smoothstep(0.015, 0.0, ringDist) * chase;
        vec3 ringCol = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.2, 0.8), fi / 6.0);
        
        col += ringCol * ring * uGlow * (1.0 + aLow);
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
