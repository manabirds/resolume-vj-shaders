/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Soft hexagonal cinema bokeh discs drift behind stretched horizontal anamorphic streaks as glowing color-temperature light leaks wash languidly across the full lens gate.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        vec2 center = vec2(sin(t * 0.7 + fi * 1.04) * 0.5, cos(t * 0.5 + fi * 1.57) * 0.3);
        vec2 d = uv - center;
        
        // Horizontal anamorphic streak
        float streak = exp(-abs(d.y) * (12.0 / uStreakLength)) * exp(-abs(d.x) * 1.5);
        // Hex bokeh disc approx
        float hex = max(abs(d.x) * 0.866 + abs(d.y) * 0.5, abs(d.y));
        float bokeh = smoothstep(0.25 + audioMod * 0.2, 0.22, hex);
        
        vec3 nodeCol = mix(vec3(0.2, 0.6, 1.0), vec3(1.0, 0.5, 0.2), uWarmth + sin(fi + t) * 0.2);
        col += nodeCol * (streak * 2.0 + bokeh * 1.5) * uGlow;
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
