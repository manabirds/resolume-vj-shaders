/*{ "ISFVSN": "2.0", "DESCRIPTION": "Cinematic anamorphic light leaks and bokeh flares main visual loop", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec3 col = vec3(0.0);
    float audioBoost = 1.0 + 1.5 * shapeAudio(uAudioMid);
    
    const int MAX_NODES = 6;
    for (int i = 0; i < MAX_NODES; i++) {
        float fi = float(i);
        vec2 pos = vec2(
            sin(t * (0.5 + fi * 0.3) + fi * 1.2) * 0.6,
            cos(t * (0.4 + fi * 0.2) + fi * 2.1) * 0.4
        );
        
        vec2 d = uv - pos;
        d.x *= uStreakLength;
        
        float r = length(d);
        float streak = 0.05 / (abs(d.y) + 0.02) * exp(-abs(d.x) * 3.0);
        float bokeh = 0.1 / (r * r + 0.05);
        
        vec3 flareCol = mix(vec3(0.0, 0.6, 1.0), vec3(1.0, 0.7, 0.2), uWarmth + 0.2 * sin(fi));
        col += flareCol * (streak + bokeh) * uGlow * audioBoost;
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
