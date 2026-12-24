/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern with spectral dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float r = length(uv);
    float safeMask = smoothstep(uCenterDim, uCenterDim + 0.15, r);
    float pattern = sin(uv.x * uSlits + t) * cos(uv.y * uSlits - t) * (1.0 + aHigh * 2.0);
    float d = abs(pattern) / max(fwidth(pattern), 1.0e-4);
    float beam = exp(-d / uBeamSharpness) * safeMask;
    vec3 col = vec3(
        beam * (0.5 + 0.5 * sin(t - uDispersion)),
        beam * (0.5 + 0.5 * sin(t)),
        beam * (0.5 + 0.5 * sin(t + uDispersion))
    ) * (1.0 + aLow);
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
