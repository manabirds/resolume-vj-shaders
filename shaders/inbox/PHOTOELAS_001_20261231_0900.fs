/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Spectral isochromatic stress-optic fringes contour an outer biaxial polariscope ring frame while compressive load pulses sweep bands around a completely dark transparent center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv);
    vec3 col = vec3(0.0);
    
    if (r > uCenterGap) {
        float stress = sin(r * uFringeFreq - t * 3.0) * cos(atan(uv.y, uv.x) * 4.0);
        vec3 fringeCol = 0.5 + 0.5 * cos(6.28318 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.2, 0.4)));
        float rimMask = smoothstep(uCenterGap, uCenterGap + 0.1, r);
        col = fringeCol * rimMask * uGlow;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
