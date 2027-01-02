/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Undulating northern lights aurora curtains sweep vertically down from the upper frame, folding through glowing sheets of emerald and violet atmospheric gas.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float noise(vec2 p) {
    return sin(p.x * 4.0 + sin(p.y * 7.0)) * cos(p.y * 4.0 - cos(p.x * 5.0));
}

float fbm(vec2 p) {
    float f = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 3; i++) {
        f += amp * noise(p);
        p *= 2.0;
        amp *= 0.5;
    }
    return f;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 p = vec2(uv.x * uScale, uv.y * 0.2 + t * 0.2);
    float n = fbm(p + vec2(0.0, t * 0.5));
    
    float curtainLine = uHeight + n * 0.15;
    float edge = smoothstep(curtainLine - 0.1, curtainLine, uv.y) * smoothstep(curtainLine + 0.4, curtainLine, uv.y);
    
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float intensity = edge * uIntensity * (1.0 + 1.5 * audioBoost);
    
    vec3 col = mix(vec3(0.0, 0.8, 0.4), vec3(0.0, 0.4, 0.9), uv.y + 0.5);
    col = mix(col, vec3(0.7, 0.1, 0.8), abs(n));
    col *= intensity;
    
    gl_FragColor = vec4(col, 1.0);
}
