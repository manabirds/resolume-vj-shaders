/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical Diffraction Grating Spectral Spikes",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 5.0, "MAX": 40.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 spectral(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(uScale, 0.1);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float kick = shapeAudio(uAudioLow);
    float shimmer = shapeAudio(uAudioHigh);
    
    float slits = floor(clamp(uSlits, 2.0, 8.0));
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 8; i++) {
        if (float(i) < slits) {
            float theta = float(i) * (3.14159265 / slits) + loopT * 0.1;
            vec2 dir = vec2(cos(theta), sin(theta));
            vec2 nDir = vec2(-dir.y, dir.x);
            
            float dAcross = abs(dot(uv, nDir));
            float dAlong = abs(dot(uv, dir));
            
            float core = exp(-dAcross * (uBeamSharpness * 3.0));
            float fringes = cos(dAlong * 25.0 - loopT * 2.0 + shimmer * 3.0);
            fringes = pow(fringes * 0.5 + 0.5, 4.0) * exp(-dAcross * uBeamSharpness);
            
            vec3 specCol = spectral(dAlong * 15.0 - loopT, uDispersion * 6.2831853);
            col += vec3(1.0) * core * 0.8;
            col += specCol * fringes * (1.2 + kick * 1.5);
        }
    }
    
    col *= uGlow;
    float centerMask = smoothstep(uCenterDim * 0.6, uCenterDim, length(uv));
    col *= centerMask;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
