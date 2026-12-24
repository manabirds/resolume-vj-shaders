/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED spectrum equalizer for LED overlays.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash11(float p) {
    p = fract(p * .1031);
    p *= p + 33.33;
    return fract((p + p) * p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    float xID = floor(abs(uv.x) * uBarCount);
    float barHeight = 0.3 + 0.4 * sin(xID * 0.5 + t) + (xID < uBarCount * 0.33 ? audioLow : (xID < uBarCount * 0.66 ? audioMid : audioHigh));
    
    if (abs(uv.x) < 0.8 && uv.y > -0.4 && uv.y < 0.4) {
        float yNorm = (uv.y + 0.4) / 0.8;
        float segID = floor(yNorm * uSegments);
        float segGrid = fract(yNorm * uSegments);
        
        if (yNorm < barHeight && segGrid > 0.15) {
            vec3 barCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.0, 0.2, 1.0), yNorm / barHeight);
            if (yNorm > barHeight - 0.08) barCol = vec3(1.0, 0.0, 0.8);
            col += barCol;
        }
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
