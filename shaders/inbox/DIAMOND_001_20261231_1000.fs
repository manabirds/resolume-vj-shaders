/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp concentric diamond wireframes bracket a clean pitch-black central logo zone on both flanks, igniting bright cross-flares at every corner junction as frames step rhythmically outward.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    float manhattan = abs(uv.x) + abs(uv.y) * uAspectSkew;
    float diamondWave = fract(manhattan * 6.0 - t);
    float line = smoothstep(0.08, 0.0, abs(diamondWave - 0.5));
    
    vec3 col = vec3(0.1, 0.8, 1.0) * line * uGlow * (1.0 + bass * 1.5);
    
    float r = length(uv);
    float aperture = smoothstep(uCenterGap - 0.05, uCenterGap, r);
    col *= aperture;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
