/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant thermal light streaks sweep across the widescreen while soft multi-colored bokeh disks drift lazily.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uStreakLength", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uWarmth", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float audioBoost = 1.0 + shapeAudio(uAudioMid) * 1.5;
    
    for(int i = 0; i < 5; i++) {
        float fi = float(i);
        float nodeX = sin(t * 0.5 + fi * 1.2) * 0.8;
        float nodeY = cos(t * 0.3 + fi * 0.8) * 0.4;
        vec2 pos = vec2(nodeX, nodeY);
        
        vec2 d = uv - pos;
        d.x *= uStreakLength;
        
        float streak = 1.0 / (dot(d, d) * 12.0 + 0.1);
        float bokeh = smoothstep(0.3, 0.0, length(uv - pos * 0.5));
        
        vec3 tint = mix(vec3(0.1, 0.6, 1.0), vec3(1.0, 0.4, 0.1), uWarmth + sin(fi + t) * 0.2);
        col += tint * (streak * 0.3 + bokeh * 0.2) * uGlow * audioBoost;
    }
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
