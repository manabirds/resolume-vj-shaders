/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    vec3 cyan = vec3(0.1, 0.6, 1.0);
    vec3 gold = vec3(1.0, 0.7, 0.2);
    vec3 tint = mix(cyan, gold, uWarmth + sin(hueShift * 6.28) * 0.2);
    
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        float nx = sin(t * 0.5 + fi * 1.2) * 0.6;
        float ny = cos(t * 0.3 + fi * 0.8) * 0.4;
        vec2 node = vec2(nx, ny);
        
        vec2 d = uv - node;
        d.x *= uStreakLength;
        float r = length(d);
        
        float streak = 0.05 / (r + 0.02);
        float bokeh = smoothstep(0.4, 0.0, r) * 0.5;
        
        float audioFactor = 1.0 + pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 2.0;
        col += tint * (streak + bokeh) * uGlow * audioFactor * (1.0 / (1.0 + fi * 0.2));
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
