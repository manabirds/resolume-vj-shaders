/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Black hole eclipse accretion disk with gravitational lensing and audio corona flare.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float tCirc = t * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    // Event Horizon Mask
    float horizon = smoothstep(uRadius, uRadius + 0.02, r);
    
    if (r > uRadius) {
        float warpedTheta = theta + uSwirl / max(r, 0.05) - tCirc;
        float diskNoise = sin(warpedTheta * 8.0 + r * 20.0) * cos(warpedTheta * 4.0);
        
        float audioLow = shapeAudio(uAudioLow);
        float coronaFalloff = exp(-abs(r - uRadius) * uCorona) * (1.0 + 2.0 * audioLow);
        
        vec3 plasmaCol = mix(vec3(1.0, 0.6, 0.1), vec3(0.1, 0.8, 1.0), sin(warpedTheta * 2.0) * 0.5 + 0.5);
        col += plasmaCol * coronaFalloff;
        
        float outerDisk = smoothstep(uRadius + 0.2, uRadius, r) * (0.5 + 0.5 * diskNoise);
        col += vec3(0.8, 0.9, 1.0) * outerDisk * horizon;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
