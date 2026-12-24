/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "CATEGORIES": [ "DIFFRACT", "Overlay" ], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern with spectral dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 30.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    float audioLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float grating = sin(uv.x * uScale + t) * cos(uv.y * uScale - t);
    float pattern = pow(abs(grating), uBeamSharpness) * uGlow;
    
    vec3 spec = spectralDispersion(r * uSlits - t * 2.0, uDispersion);
    vec3 col = spec * pattern * (1.0 + audioLow * 1.5 + audioHigh * 0.8);
    
    float crosshair = (smoothstep(0.01, 0.0, abs(uv.x)) + smoothstep(0.01, 0.0, abs(uv.y))) * 0.5;
    col += vec3(0.5, 0.9, 1.0) * crosshair * (1.0 + audioLow);
    
    col *= (1.0 - uCenterDim * smoothstep(0.5, 0.0, r));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
