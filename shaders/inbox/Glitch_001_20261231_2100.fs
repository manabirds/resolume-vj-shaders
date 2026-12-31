/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "High-contrast neon data streams tear across the screen via aggressive horizontal slice displacements and RGB splitting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSliceCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 } ] }*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    return fract(p * p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float sliceId = floor(uv.y * uSliceCount + t * 5.0);
    float glitchOffset = (hash11(sliceId) - 0.5) * 0.1 * uIntensity * (sin(t * 10.0) > 0.8 ? 1.0 : 0.0);
    
    vec2 uvR = uv + vec2(glitchOffset + 0.02, 0.0);
    vec2 uvG = uv + vec2(glitchOffset, 0.0);
    vec2 uvB = uv + vec2(glitchOffset - 0.02, 0.0);
    
    float streamR = step(0.9, fract(uvR.x * 5.0 + t * 2.0));
    float streamG = step(0.9, fract(uvG.x * 5.0 + t * 2.0 + 0.1));
    float streamB = step(0.9, fract(uvB.x * 5.0 + t * 2.0 + 0.2));
    
    vec3 col = vec3(streamR, streamG, streamB) * uIntensity;
    col /= (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
