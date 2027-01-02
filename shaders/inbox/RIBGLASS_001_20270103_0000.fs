/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Vertical fluted glass cylinders refract shifting iridescent liquid color gradients into crisp linear bands of chromatic separation.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.2, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float ribX = fract(uv.x * uRibs) - 0.5;
    float normalZ = sqrt(max(0.0, 0.25 - ribX * ribX));
    float refractOffset = ribX * uRefraction * (1.0 + audioBoost);
    
    float flowY = uv.y + sin(t + uv.x * 2.0) * 0.2;
    float colorPhase = flowY * 3.0 + refractOffset * uIridescence + hueShift * 6.2831853;
    
    vec3 col = vec3(
        sin(colorPhase),
        sin(colorPhase + 2.0943),
        sin(colorPhase + 4.18879)
    ) * 0.5 + 0.5;
    
    col *= normalZ * (1.5 + audioBoost);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
