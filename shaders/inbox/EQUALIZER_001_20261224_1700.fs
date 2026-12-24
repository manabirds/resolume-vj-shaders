/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float ax = abs(uv.x);
    float edgeFade = smoothstep(1.15, 0.75, ax);
    
    float barCount = floor(uBarCount);
    float segments = floor(uSegments);
    
    float xId = floor(ax * barCount);
    float xCoord = fract(ax * barCount) - 0.5;
    
    if (ax < 0.8) {
        float audioDrive = mix(mix(shapeAudio(uAudioLow), shapeAudio(uAudioMid), step(0.3, xId / barCount)), shapeAudio(uAudioHigh), step(0.7, xId / barCount));
        float baseHeight = 0.2 + 0.5 * sin(xId * 0.4 + t) + 0.8 * audioDrive;
        
        float yId = floor((uv.y + 0.5) * segments);
        float yNorm = (yId + 0.5) / segments - 0.5;
        
        if (yNorm >= -0.5 && yNorm <= baseHeight) {
            float cellDist = abs(uv.y - yNorm);
            float cellMask = smoothstep(0.02 / segments, 0.0, abs(xCoord) - 0.35) * smoothstep(0.02 / segments, 0.0, abs(uv.y - yNorm) - (0.45 / segments));
            
            vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.0, 0.2, 0.9), yNorm / 0.8);
            if (yNorm > baseHeight - 0.08) barCol = vec3(1.0, 0.0, 0.8);
            
            col += barCol * cellMask * 1.5;
        }
    }
    
    col *= edgeFade;
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
