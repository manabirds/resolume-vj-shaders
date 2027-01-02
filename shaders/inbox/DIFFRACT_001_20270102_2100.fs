/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Laser light splits into vibrant red, green, and blue interference spectra through an optical grating simulation.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 30.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float crosshair = exp(-abs(uv.x) * uBeamSharpness) + exp(-abs(uv.y) * uBeamSharpness);
    
    float grating = sin(r * uSlits * 6.2831853 - t * 3.0);
    vec3 spec = spectralDispersion(grating * uDispersion + t, 1.2);
    
    vec3 col = spec * crosshair * (1.0 + audio * 1.5) * uGlow;
    col *= smoothstep(uCenterDim, uCenterDim + 0.2, r);
    col = col / (1.0 + col);
    
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
