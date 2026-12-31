/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating patterns disperse light into sharp spectral bands.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass + uAudioLow);
    float high = shapeAudio(audioHigh + uAudioHigh);
    
    float grating = sin(uv.x * uSlits + t) * cos(uv.y * uSlits - t);
    float pattern = pow(abs(grating), uBeamSharpness);
    
    vec3 col = vec3(0.0);
    col.r += pattern * (0.5 + 0.5 * sin(uv.x * uDispersion + t));
    col.g += pattern * (0.5 + 0.5 * cos(uv.x * uDispersion * 1.2 - t));
    col.b += pattern * (0.5 + 0.5 * sin(uv.x * uDispersion * 1.5 + 2.0));
    
    col *= (1.0 + bass * 2.0 + high);
    col *= smoothstep(uCenterDim, uCenterDim + 0.2, r);
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * uGlow, alpha);
}
