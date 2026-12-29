/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating 3-wavelength RGB spectral dispersion interference pattern.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 spectralDispersion(float x, float disp) { return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5; }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float tCirc = t * 6.2831853;
    
    float grating = sin(uv.x * uSlits + tCirc) * cos(uv.y * uSlits - tCirc);
    float interference = pow(abs(grating), uBeamSharpness);
    
    vec3 spec = spectralDispersion(r * 10.0 - tCirc * 2.0, uDispersion);
    float audioKick = shapeAudio(uAudioLow);
    float audioShimmer = shapeAudio(uAudioHigh);
    
    vec3 col = spec * interference * uGlow * (1.0 + 2.0 * audioKick + audioShimmer);
    col *= smoothstep(uCenterDim, uCenterDim + 0.3, r);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
