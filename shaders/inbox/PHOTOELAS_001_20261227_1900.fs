/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric rainbow isochromatic stress rings ripple across the outer edges while leaving a pristine pitch-black circular arena completely unobstructed in the center.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float stress = sin((r - uCenterGap) * uFringeFreq - t * 3.0 + bass * 2.0);
    
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.3, 0.6)));
    float mask = smoothstep(uCenterGap, uCenterGap + 0.15, r);
    
    col *= uGlow * mask;
    col = clamp((1.0 - exp(-col * 1.3)), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
