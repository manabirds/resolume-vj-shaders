/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine glowing optical fiber filaments shoot outward like a stellar sunburst from a perfectly dark central exclusion zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 64.0 }, { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    if (r >= uCenterGap) {
        float angleId = floor((theta + 3.14159265) / (6.2831853 / uFiberCount));
        float localTheta = fract((theta + 3.14159265) / (6.2831853 / uFiberCount) + t * 0.1) - 0.5;
        
        float fiberMask = smoothstep(0.12, 0.02, abs(localTheta) + uTipCurl * sin(r * 5.0 - t));
        float radialFalloff = smoothstep(uCenterGap, uCenterGap + 0.1, r) * smoothstep(1.2, 0.4, r);
        
        float pulsePos = fract(t * uPulseRate - r * 0.8);
        float spark = smoothstep(0.08, 0.0, abs(fract(theta * 3.0 + t) - 0.5)) * exp(-abs(r - (0.4 + 0.4 * pulsePos)) * 12.0);
        
        vec3 fiberCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.2, 1.0, 0.7), sin(angleId));
        col = fiberCol * fiberMask * radialFalloff * uGlow * (1.2 + 2.0 * audioBoost);
        col += vec3(1.0, 1.0, 1.2) * spark * (1.5 + 2.0 * audioBoost);
    }
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
