/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating spectral interference on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 100.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    float audioKick = shapeAudio(uAudioLow);
    float audioShimmer = shapeAudio(uAudioHigh);
    
    float pattern = sin(uv.x * uSlits * 3.14159 + t) * cos(uv.y * uSlits * 3.14159 - t);
    float beam = exp(-abs(uv.y) * uBeamSharpness) + exp(-abs(uv.x) * uBeamSharpness);
    
    vec3 col = vec3(0.0);
    float xDisp = uv.x * uScale + t;
    col.r += sin(xDisp - uDisp) * 0.5 + 0.5;
    col.g += sin(xDisp) * 0.5 + 0.5;
    col.b += sin(xDisp + uDisp) * 0.5 + 0.5;
    
    col *= beam * (1.0 + pattern * 0.5);
    col *= (1.0 + audioKick * 2.0 + audioShimmer);
    
    float centerMask = smoothstep(uCenterDim, uCenterDim + 0.15, r);
    col *= centerMask;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
