/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating spectral dispersion interference pattern.", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
} 

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float pattern = sin(uv.x * uSlits * 10.0 + t) * cos(uv.y * uSlits * 10.0 - t);
    float interference = pow(abs(pattern), uBeamSharpness);
    
    vec3 col = spectralDispersion(r * uScale - t, uDispersion) * interference * uGlow;
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    col += vec3(1.0, 0.8, 0.2) * audioKick * 0.8;
    col += vec3(0.0, 1.0, 0.9) * audioHigh * sin(theta * 6.0 + t * 2.0) * 0.5;
    
    col *= smoothstep(0.0, uCenterDim, r);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
