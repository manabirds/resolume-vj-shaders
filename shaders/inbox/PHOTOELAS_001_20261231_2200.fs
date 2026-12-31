/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope isochromatic fringe lines swirl around the viewport edges while keeping the core dark.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.1, r);
    
    float stressField = sin(r * uFringeFreq - t * 2.0 + sin(theta * 4.0 + t) * 0.5);
    float fringeOrder = abs(stressField);
    
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (fringeOrder * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.33, 0.67)));
    col *= smoothstep(0.0, 0.2, fringeOrder) * uGlow * centerMask;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
