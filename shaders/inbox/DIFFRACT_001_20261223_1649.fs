/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating spectral dispersion overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 36.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.8 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 30.0, "MIN": 10.0, "MAX": 60.0 },
    { "NAME": "uCenterDim", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float shimmer = pow(clamp(uAudioHigh + audioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float crossX = exp(-abs(uv.y) * uBeamSharpness) * exp(-abs(uv.x) * 2.0);
    float crossY = exp(-abs(uv.x) * uBeamSharpness) * exp(-abs(uv.y) * 2.0);
    vec3 crossCol = vec3(0.9, 0.95, 1.0) * (crossX + crossY) * 1.5;
    
    float gratingPhase = theta * uSlits + sin(loopT) * 2.0;
    float diffractionR = r * 15.0 - loopT * 4.0;
    
    vec3 spec = spectralDispersion(gratingPhase + diffractionR, uDispersion);
    float slitBeams = pow(max(cos(gratingPhase), 0.0), 12.0);
    
    float radialFalloff = exp(-r * 3.0) * (1.0 + shimmer * 1.5);
    vec3 diffractedLight = spec * slitBeams * radialFalloff * uGlow * (1.2 + kick * 2.0);
    
    vec3 col = crossCol + diffractedLight;
    
    if (uCenterDim) {
        col *= smoothstep(0.06, 0.22, r);
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
