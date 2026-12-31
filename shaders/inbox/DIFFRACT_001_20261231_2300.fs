/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An optical diffraction grating pattern simulates vibrant 3-wavelength RGB spectral interference bands.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uCenterDim", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float TWO_PI = 6.2831853;

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft) { return pow(clamp(rawFft, 0.0, 1.0), 2.5);
}

vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    float bass = shapedFft(audioBass);
    float high = shapedFft(audioHigh);
    
    vec2 gridUV = uv * uScale;
    float grating = sin(gridUV.x * uSlits + t) * cos(gridUV.y * uSlits - t);
    
    float interference = pow(abs(grating), uBeamSharpness);
    float crosshair = smoothstep(0.02, 0.0, abs(uv.x)) + smoothstep(0.02, 0.0, abs(uv.y));
    
    float phaseShift = (gridUV.x + gridUV.y) * uDispersion + t;
    vec3 specColor = spectralDispersion(phaseShift, 1.57);
    
    vec3 col = specColor * interference * (1.0 + bass * 2.0) * uGlow;
    col += vec3(0.1, 0.8, 1.0) * crosshair * (0.5 + high);
    
    if (uCenterDim) {
        float mask = smoothstep(0.05, 0.35, length(uv));
        col *= mask;
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
